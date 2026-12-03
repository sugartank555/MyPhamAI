from pathlib import Path

from docx import Document
from docx.enum.table import WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor


ROOT = Path(__file__).resolve().parents[1]
OUT_DIR = ROOT / "artifacts" / "bao-cao-tien-do-tuan-1-den-5"
WORK_DIR = OUT_DIR / "work"
OUT_DIR.mkdir(parents=True, exist_ok=True)
WORK_DIR.mkdir(parents=True, exist_ok=True)
OUTPUT = WORK_DIR / "Bao-cao-tien-do-tuan-1-den-5-draft.docx"

NAVY = "17365D"
PALE_BLUE = "EAF2F8"
LIGHT_GRAY = "F5F7FA"
GRID = "D9D9D9"
NOTE = "9C5700"


def set_run_font(run, size=12, bold=None, italic=None, color="000000"):
    name = "Times New Roman"
    run.font.name = name
    rpr = run._element.get_or_add_rPr()
    rpr.rFonts.set(qn("w:ascii"), name)
    rpr.rFonts.set(qn("w:hAnsi"), name)
    rpr.rFonts.set(qn("w:eastAsia"), name)
    run.font.size = Pt(size)
    run.font.color.rgb = RGBColor.from_string(color)
    if bold is not None:
        run.bold = bold
    if italic is not None:
        run.italic = italic


def format_paragraph(paragraph, align=None, before=0, after=6, line=1.2):
    if align is not None:
        paragraph.alignment = align
    fmt = paragraph.paragraph_format
    fmt.space_before = Pt(before)
    fmt.space_after = Pt(after)
    fmt.line_spacing = line


def set_cell_shading(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = tc_pr.find(qn("w:shd"))
    if shd is None:
        shd = OxmlElement("w:shd")
        tc_pr.append(shd)
    shd.set(qn("w:fill"), fill)


def set_cell_margins(cell, top=120, start=140, bottom=120, end=140):
    tc_pr = cell._tc.get_or_add_tcPr()
    tc_mar = tc_pr.first_child_found_in("w:tcMar")
    if tc_mar is None:
        tc_mar = OxmlElement("w:tcMar")
        tc_pr.append(tc_mar)
    for margin, value in (("top", top), ("start", start), ("bottom", bottom), ("end", end)):
        node = tc_mar.find(qn(f"w:{margin}"))
        if node is None:
            node = OxmlElement(f"w:{margin}")
            tc_mar.append(node)
        node.set(qn("w:w"), str(value))
        node.set(qn("w:type"), "dxa")


def set_table_borders(table, color=GRID, size=8):
    tbl_pr = table._tbl.tblPr
    borders = tbl_pr.first_child_found_in("w:tblBorders")
    if borders is None:
        borders = OxmlElement("w:tblBorders")
        tbl_pr.append(borders)
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        node = borders.find(qn(f"w:{edge}"))
        if node is None:
            node = OxmlElement(f"w:{edge}")
            borders.append(node)
        node.set(qn("w:val"), "single")
        node.set(qn("w:sz"), str(size))
        node.set(qn("w:color"), color)


def set_repeat_table_header(row):
    tr_pr = row._tr.get_or_add_trPr()
    tbl_header = OxmlElement("w:tblHeader")
    tbl_header.set(qn("w:val"), "true")
    tr_pr.append(tbl_header)


def add_page_number(paragraph):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = paragraph.add_run("Trang ")
    set_run_font(run, size=10)
    begin = OxmlElement("w:fldChar")
    begin.set(qn("w:fldCharType"), "begin")
    text = OxmlElement("w:instrText")
    text.set(qn("xml:space"), "preserve")
    text.text = "PAGE"
    end = OxmlElement("w:fldChar")
    end.set(qn("w:fldCharType"), "end")
    run._r.extend([begin, text, end])


def add_heading(doc, text, level=1):
    paragraph = doc.add_paragraph(style=f"Heading {level}")
    format_paragraph(paragraph, before=8, after=5)
    paragraph.paragraph_format.keep_with_next = True
    run = paragraph.add_run(text)
    set_run_font(run, size=15 if level == 1 else 13, bold=True)
    return paragraph


def add_body(doc, text, bold_lead=None, after=6):
    paragraph = doc.add_paragraph()
    format_paragraph(paragraph, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=after)
    if bold_lead and text.startswith(bold_lead):
        first = paragraph.add_run(bold_lead)
        set_run_font(first, bold=True)
        rest = paragraph.add_run(text[len(bold_lead):])
        set_run_font(rest)
    else:
        set_run_font(paragraph.add_run(text))
    return paragraph


def add_bullet(doc, text):
    paragraph = doc.add_paragraph(style="List Bullet")
    format_paragraph(paragraph, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=3)
    set_run_font(paragraph.add_run(text))
    return paragraph


def add_image_note(doc, number, instruction, caption):
    paragraph = doc.add_paragraph()
    format_paragraph(paragraph, align=WD_ALIGN_PARAGRAPH.CENTER, before=8, after=3, line=1.15)
    paragraph.paragraph_format.keep_with_next = True
    run = paragraph.add_run(f"[CHÈN HÌNH {number}: {instruction}]")
    set_run_font(run, size=11, bold=True, italic=True, color=NOTE)

    caption_p = doc.add_paragraph()
    format_paragraph(caption_p, align=WD_ALIGN_PARAGRAPH.CENTER, after=10)
    caption_run = caption_p.add_run(f"Chú thích đề xuất: Hình {number}. {caption}")
    set_run_font(caption_run, size=11, italic=True, color="595959")


def add_week_table(doc, plan, completed, result, status):
    table = doc.add_table(rows=4, cols=2)
    table.autofit = False
    widths = [1.35, 5.15]
    rows = [
        ("Theo kế hoạch", plan),
        ("Đã thực hiện", completed),
        ("Kết quả", result),
        ("Trạng thái", status),
    ]
    for index, (label, value) in enumerate(rows):
        left, right = table.rows[index].cells
        left.width = Inches(widths[0])
        right.width = Inches(widths[1])
        set_cell_shading(left, PALE_BLUE)
        if index % 2:
            set_cell_shading(right, LIGHT_GRAY)
        for cell in (left, right):
            set_cell_margins(cell)
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        lp = left.paragraphs[0]
        format_paragraph(lp, after=0)
        set_run_font(lp.add_run(label), size=11, bold=True)
        rp = right.paragraphs[0]
        format_paragraph(rp, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=0, line=1.1)
        set_run_font(rp.add_run(value), size=11, bold=(label == "Trạng thái"))
    set_table_borders(table)
    doc.add_paragraph().paragraph_format.space_after = Pt(0)


def build_document():
    doc = Document()
    section = doc.sections[0]
    section.page_width = Inches(8.5)
    section.page_height = Inches(11)
    section.top_margin = Inches(0.75)
    section.bottom_margin = Inches(0.7)
    section.left_margin = Inches(0.85)
    section.right_margin = Inches(0.75)

    normal = doc.styles["Normal"]
    normal.font.name = "Times New Roman"
    normal._element.rPr.rFonts.set(qn("w:ascii"), "Times New Roman")
    normal._element.rPr.rFonts.set(qn("w:hAnsi"), "Times New Roman")
    normal.font.size = Pt(12)
    for style_name in ("Title", "Heading 1", "Heading 2"):
        style = doc.styles[style_name]
        style.font.name = "Times New Roman"
        style._element.rPr.rFonts.set(qn("w:ascii"), "Times New Roman")
        style._element.rPr.rFonts.set(qn("w:hAnsi"), "Times New Roman")
        style.font.color.rgb = RGBColor(0, 0, 0)

    add_page_number(section.footer.paragraphs[0])

    # Trang bìa
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=2)
    set_run_font(p.add_run("TRƯỜNG ĐẠI HỌC TÀI NGUYÊN VÀ MÔI TRƯỜNG TP HỒ CHÍ MINH"), size=13, bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=42)
    set_run_font(p.add_run("KHOA CÔNG NGHỆ THÔNG TIN"), size=13, bold=True)

    p = doc.add_paragraph(style="Title")
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=24, after=12)
    set_run_font(p.add_run("BÁO CÁO TIẾN ĐỘ TỪ TUẦN 1 ĐẾN TUẦN 5"), size=20, bold=True)

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=30, line=1.25)
    set_run_font(
        p.add_run("NGHIÊN CỨU ỨNG DỤNG AI TRONG TƯ VẤN MỸ PHẨM\nKẾT HỢP IOT TRONG QUẢN LÝ NHẬP XUẤT KHO"),
        size=16,
        bold=True,
    )

    info = [
        ("Sinh viên thực hiện", "Bùi Hải Đường"),
        ("Mã số sinh viên", "1150080012"),
        ("Lớp", "11_DH_CNPM_1"),
        ("Giảng viên hướng dẫn", "ThS. Nguyễn Thanh Truyền"),
        ("Thời gian báo cáo", "Từ 24/08/2026 đến 27/09/2026"),
    ]
    info_table = doc.add_table(rows=len(info), cols=2)
    info_table.autofit = False
    set_table_borders(info_table, color="FFFFFF", size=0)
    for row, (label, value) in zip(info_table.rows, info):
        row.cells[0].width = Inches(2.15)
        row.cells[1].width = Inches(4.25)
        for cell in row.cells:
            set_cell_margins(cell, top=80, bottom=80)
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        left = row.cells[0].paragraphs[0]
        format_paragraph(left, after=0)
        set_run_font(left.add_run(label + ":"), bold=True)
        right = row.cells[1].paragraphs[0]
        format_paragraph(right, after=0)
        set_run_font(right.add_run(value))

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=70, after=0)
    set_run_font(p.add_run("TP. Hồ Chí Minh, tháng 9 năm 2026"))
    doc.add_page_break()

    # Tổng quan
    add_heading(doc, "1 Tổng quan tiến độ", 1)
    add_body(
        doc,
        "Báo cáo trình bày kết quả thực hiện đề tài từ Tuần 1 đến Tuần 5, tương ứng giai đoạn xác định hướng đề tài, khảo sát nghiệp vụ, phân tích hệ thống, thiết kế hệ thống và bắt đầu cài đặt các chức năng nền tảng. Đến thời điểm báo cáo, nội dung Tuần 1 đến Tuần 4 đã hoàn thành; nội dung Tuần 5 đã hoàn thành phần chính và đang được kiểm thử, hoàn thiện.",
    )

    summary = doc.add_table(rows=1, cols=5)
    summary.autofit = False
    widths = [0.65, 1.25, 3.05, 0.9, 0.75]
    headers = ["Tuần", "Thời gian", "Nội dung chính", "Trạng thái", "Tiến độ"]
    for i, (cell, header) in enumerate(zip(summary.rows[0].cells, headers)):
        cell.width = Inches(widths[i])
        set_cell_shading(cell, NAVY)
        set_cell_margins(cell, top=100, bottom=100)
        cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        p = cell.paragraphs[0]
        format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=0)
        set_run_font(p.add_run(header), size=10.5, bold=True, color="FFFFFF")
    set_repeat_table_header(summary.rows[0])

    summary_rows = [
        ("1", "24/08–30/08", "Xác định đề tài và công nghệ", "Hoàn thành", "100%"),
        ("2", "31/08–06/09", "Khảo sát nghiệp vụ và yêu cầu", "Hoàn thành", "100%"),
        ("3", "07/09–13/09", "Phân tích người dùng và chức năng", "Hoàn thành", "100%"),
        ("4", "14/09–20/09", "Thiết kế hệ thống và cơ sở dữ liệu", "Hoàn thành", "100%"),
        ("5", "21/09–27/09", "Cài đặt dữ liệu và chức năng nền tảng", "Đang hoàn thiện", "90%"),
    ]
    for row_index, values in enumerate(summary_rows):
        cells = summary.add_row().cells
        for i, (cell, value) in enumerate(zip(cells, values)):
            cell.width = Inches(widths[i])
            if row_index % 2:
                set_cell_shading(cell, PALE_BLUE)
            set_cell_margins(cell, top=100, bottom=100)
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
            p = cell.paragraphs[0]
            format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER if i != 2 else WD_ALIGN_PARAGRAPH.LEFT, after=0, line=1.05)
            set_run_font(p.add_run(value), size=10.5, bold=(i == 4))
    set_table_borders(summary)

    add_body(doc, "Tiến độ chung: Khoảng 98% khối lượng công việc theo kế hoạch của năm tuần đầu đã hoàn thành.", bold_lead="Tiến độ chung:")
    doc.add_page_break()

    # Tuần 1
    add_heading(doc, "2 Tuần 1 từ 24 08 đến 30 08 2026", 1)
    add_week_table(
        doc,
        "Tìm hiểu yêu cầu đồ án, lựa chọn và xác định hướng thực hiện đề tài; tìm hiểu các công nghệ dự kiến sử dụng.",
        "Đã nghiên cứu yêu cầu của đồ án tốt nghiệp, lựa chọn đề tài website bán mỹ phẩm tích hợp AI và IoT, xác định mục tiêu, đối tượng sử dụng, phạm vi chức năng và hướng triển khai. Đồng thời tìm hiểu các công nghệ ASP.NET Core 8 MVC, C#, Entity Framework Core, SQL Server, DeepSeek API, ZXing Browser, ESP32-S3 và Microsoft Azure.",
        "Xác định tên đề tài, mục tiêu, phạm vi nghiên cứu, công nghệ và lộ trình thực hiện ban đầu.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "2 1 Công việc đã thực hiện", 2)
    add_bullet(doc, "Tìm hiểu yêu cầu, hình thức và sản phẩm cần đạt của đồ án tốt nghiệp.")
    add_bullet(doc, "Lựa chọn hướng xây dựng website bán mỹ phẩm có chức năng bán hàng, quản lý kho, AI tư vấn và IoT hỗ trợ nhận diện mã vạch.")
    add_bullet(doc, "Xác định ba nhóm người dùng chính gồm khách hàng, nhân viên và quản trị viên.")
    add_bullet(doc, "Lựa chọn nền tảng ASP.NET Core 8 MVC, SQL Server và các công nghệ tích hợp phù hợp với phạm vi đề tài.")
    add_image_note(doc, 1, "Chụp trang bìa hoặc phần tên đề tài trong đề cương đã được xác định", "Tên đề tài và thông tin sinh viên trong đề cương đồ án")
    add_image_note(doc, 2, "Chụp Visual Studio đang mở MyPhamAI.sln hoặc trang thông tin phiên bản .NET 8", "Môi trường và công nghệ được lựa chọn để phát triển hệ thống")
    doc.add_page_break()

    # Tuần 2
    add_heading(doc, "3 Tuần 2 từ 31 08 đến 06 09 2026", 1)
    add_week_table(
        doc,
        "Khảo sát website bán mỹ phẩm, quy trình mua hàng, quản lý đơn hàng, nhập kho, xuất kho và xác định yêu cầu hệ thống.",
        "Đã khảo sát các chức năng phổ biến của website bán mỹ phẩm; phân tích hành trình xem sản phẩm, tìm kiếm, thêm giỏ hàng, đặt hàng, thanh toán và theo dõi đơn. Đã tìm hiểu quy trình quản lý đơn hàng, nhập kho, xuất kho, kiểm kê và theo dõi tồn kho theo lô.",
        "Hình thành danh sách yêu cầu chức năng và yêu cầu phi chức năng làm cơ sở cho bước phân tích hệ thống.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "3 1 Kết quả khảo sát", 2)
    add_bullet(doc, "Khách hàng cần xem, tìm kiếm, lọc và so sánh thông tin sản phẩm mỹ phẩm.")
    add_bullet(doc, "Quy trình mua hàng cần hỗ trợ giỏ hàng, địa chỉ giao hàng, mã giảm giá, COD hoặc PayOS và theo dõi trạng thái đơn.")
    add_bullet(doc, "Quản lý kho cần theo dõi lô sản phẩm, hạn dùng, tồn kho, lịch sử nhập xuất và kết quả kiểm kê.")
    add_bullet(doc, "Mã vạch được sử dụng để nhận diện, đối chiếu sản phẩm trước khi xác nhận phiếu nhập hoặc phiếu xuất.")
    add_image_note(doc, 3, "Chụp một hoặc hai website mỹ phẩm đã khảo sát, ưu tiên trang sản phẩm và giỏ hàng", "Giao diện website bán mỹ phẩm được sử dụng để tham khảo nghiệp vụ")
    add_image_note(doc, 4, "Chèn sơ đồ quy trình mua hàng hoặc quy trình nhập xuất kho đã tổng hợp", "Quy trình nghiệp vụ được khảo sát và xác định")
    doc.add_page_break()

    # Tuần 3
    add_heading(doc, "4 Tuần 3 từ 07 09 đến 13 09 2026", 1)
    add_week_table(
        doc,
        "Phân tích hệ thống, xác định các nhóm người dùng, quy trình nghiệp vụ và các chức năng chính.",
        "Đã phân tích khách vãng lai và ba nhóm người dùng đăng nhập; xác định quyền hạn của khách hàng, nhân viên và quản trị viên. Đã mô tả các quy trình đặt hàng, thanh toán, xử lý đơn, nhập kho, xuất kho, kiểm kê, AI tư vấn và dự báo tồn kho.",
        "Hoàn thành danh sách tác nhân, nhóm chức năng, quy tắc nghiệp vụ và luồng xử lý chính của hệ thống.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "4 1 Nhóm người dùng", 2)
    add_bullet(doc, "Khách vãng lai: xem, tìm kiếm sản phẩm, đăng ký và đăng nhập.")
    add_bullet(doc, "Khách hàng: quản lý tài khoản, giỏ hàng, đặt hàng, thanh toán, theo dõi đơn, đánh giá và sử dụng AI tư vấn.")
    add_bullet(doc, "Nhân viên: xử lý đơn hàng, lập phiếu nhập, phiếu xuất, kiểm kê và quét mã vạch.")
    add_bullet(doc, "Quản trị viên: quản lý dữ liệu, người dùng, kho, nội dung, thống kê và dự báo tồn kho.")
    add_image_note(doc, 5, "Chèn bảng phân quyền hoặc sơ đồ tác nhân và nhóm chức năng", "Các nhóm người dùng và chức năng tương ứng")
    add_image_note(doc, 6, "Chèn sơ đồ hoạt động của một quy trình chính như đặt hàng hoặc nhập kho", "Luồng nghiệp vụ chính đã được phân tích")
    doc.add_page_break()

    # Tuần 4
    add_heading(doc, "5 Tuần 4 từ 14 09 đến 20 09 2026", 1)
    add_week_table(
        doc,
        "Thiết kế hệ thống, xây dựng sơ đồ Use Case, thiết kế cơ sở dữ liệu và giao diện tổng thể của website.",
        "Đã lựa chọn kiến trúc ASP.NET Core MVC theo các lớp giao diện, điều khiển, nghiệp vụ và dữ liệu; xây dựng Use Case tổng quát; thiết kế các nhóm bảng tài khoản, sản phẩm, bán hàng, kho, AI và vận hành; định hướng giao diện responsive cho khách hàng, nhân viên và quản trị viên.",
        "Hoàn thành thiết kế tổng thể, mô hình dữ liệu và cấu trúc dự án để chuyển sang giai đoạn cài đặt.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "5 1 Nội dung thiết kế", 2)
    add_bullet(doc, "Kiến trúc MVC tách giao diện, controller, service và Entity Framework Core.")
    add_bullet(doc, "Cơ sở dữ liệu bảo đảm quan hệ giữa người dùng, sản phẩm, đơn hàng, thanh toán và chứng từ kho.")
    add_bullet(doc, "Phân tách khu vực quản trị viên, nhân viên và giao diện khách hàng.")
    add_bullet(doc, "Giao diện được định hướng responsive để sử dụng trên máy tính và điện thoại.")
    add_image_note(doc, 7, "Chèn sơ đồ Use Case tổng quát của hệ thống", "Sơ đồ Use Case tổng quát của website MyPhamAI")
    add_image_note(doc, 8, "Chèn sơ đồ cơ sở dữ liệu hoặc ảnh Database Diagram trong SQL Server", "Thiết kế cơ sở dữ liệu của hệ thống")
    add_image_note(doc, 9, "Chèn bản phác thảo hoặc ảnh giao diện trang chủ, trang sản phẩm và trang quản trị", "Thiết kế giao diện tổng thể của website")
    doc.add_page_break()

    # Tuần 5
    add_heading(doc, "6 Tuần 5 từ 21 09 đến 27 09 2026", 1)
    add_week_table(
        doc,
        "Xây dựng cơ sở dữ liệu; cài đặt quản lý tài khoản, đăng ký, đăng nhập, phân quyền, danh mục và thương hiệu.",
        "Đã xây dựng ApplicationDbContext và migration cho cơ sở dữ liệu; cài đặt đăng ký, đăng nhập, đăng xuất, hồ sơ tài khoản và phân quyền theo vai trò. Đã xây dựng chức năng quản lý danh mục, thương hiệu và dữ liệu mẫu. Mã nguồn đã được biên dịch thành công; phần kiểm thử dữ liệu và quyền truy cập đang tiếp tục hoàn thiện.",
        "Các chức năng nền tảng đã hoạt động và tạo cơ sở để phát triển quản lý sản phẩm trong Tuần 6.",
        "Đang hoàn thiện, đạt khoảng 90%.",
    )
    add_heading(doc, "6 1 Kết quả cài đặt", 2)
    add_bullet(doc, "Tạo mô hình dữ liệu và cấu hình quan hệ bằng Entity Framework Core.")
    add_bullet(doc, "Cài đặt xác thực bằng cookie, băm mật khẩu và kiểm tra quyền truy cập ở phía máy chủ.")
    add_bullet(doc, "Cài đặt các màn hình đăng ký, đăng nhập, hồ sơ và đổi mật khẩu.")
    add_bullet(doc, "Cài đặt chức năng quản trị danh mục, thương hiệu và dữ liệu nền.")
    add_bullet(doc, "Kiểm tra biên dịch dự án thành công, không có lỗi và không có cảnh báo.")
    add_image_note(doc, 10, "Chụp SQL Server Object Explorer hoặc danh sách migration và các bảng đã tạo", "Cơ sở dữ liệu và các bảng nền tảng của hệ thống")
    add_image_note(doc, 11, "Chụp giao diện đăng ký, đăng nhập và một màn hình phân quyền quản trị", "Chức năng tài khoản và phân quyền đã cài đặt")
    add_image_note(doc, 12, "Chụp màn hình quản lý danh mục hoặc thương hiệu trong khu vực quản trị", "Chức năng quản lý danh mục và thương hiệu")
    add_image_note(doc, 13, "Chụp cửa sổ Build Output hiển thị Build succeeded, 0 Warning, 0 Error", "Kết quả kiểm tra biên dịch dự án MyPhamAI")
    doc.add_page_break()

    # Đánh giá và kế hoạch
    add_heading(doc, "7 Đánh giá chung", 1)
    add_body(doc, "Kết quả: Đề tài đã hoàn thành giai đoạn xác định hướng nghiên cứu, khảo sát, phân tích và thiết kế hệ thống. Các chức năng nền tảng của Tuần 5 đã được cài đặt và đang trong giai đoạn kiểm thử, hoàn thiện. Nội dung thực hiện bám theo kế hoạch trong đề cương chi tiết.", bold_lead="Kết quả:")
    add_body(doc, "Khó khăn: Phạm vi đề tài kết hợp thương mại điện tử, AI và IoT nên số lượng chức năng và quan hệ dữ liệu tương đối lớn. Việc tích hợp các dịch vụ bên ngoài cũng yêu cầu cấu hình bảo mật, xử lý lỗi và kiểm thử riêng.", bold_lead="Khó khăn:")
    add_body(doc, "Hướng xử lý: Tách nghiệp vụ thành các service và interface, triển khai theo từng nhóm chức năng, kiểm tra quyền truy cập ở phía máy chủ và chỉ tích hợp AI, thanh toán, mã vạch sau khi chức năng nền tảng ổn định.", bold_lead="Hướng xử lý:")

    add_heading(doc, "8 Kế hoạch Tuần 6", 1)
    add_body(doc, "Trong Tuần 6 từ 28/09 đến 04/10/2026, đề tài tiếp tục xây dựng chức năng quản lý sản phẩm, hình ảnh, giá bán, loại da, công dụng, thành phần, tìm kiếm và lọc sản phẩm. Đồng thời kiểm thử dữ liệu sản phẩm và hoàn thiện giao diện danh sách, chi tiết sản phẩm.")

    add_heading(doc, "9 Danh sách hình cần bổ sung", 1)
    image_list = [
        "Hình 1: Trang đề cương thể hiện tên đề tài.",
        "Hình 2: Visual Studio và công nghệ sử dụng.",
        "Hình 3: Website bán mỹ phẩm đã khảo sát.",
        "Hình 4: Quy trình mua hàng hoặc nhập xuất kho.",
        "Hình 5: Nhóm người dùng và chức năng.",
        "Hình 6: Sơ đồ hoạt động của quy trình chính.",
        "Hình 7: Sơ đồ Use Case tổng quát.",
        "Hình 8: Sơ đồ cơ sở dữ liệu.",
        "Hình 9: Thiết kế giao diện tổng thể.",
        "Hình 10: Cơ sở dữ liệu hoặc migration đã tạo.",
        "Hình 11: Đăng ký, đăng nhập và phân quyền.",
        "Hình 12: Quản lý danh mục hoặc thương hiệu.",
        "Hình 13: Kết quả build dự án.",
    ]
    for item in image_list:
        add_bullet(doc, item)

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.RIGHT, before=24, after=3)
    set_run_font(p.add_run("Sinh viên thực hiện"), bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.RIGHT, before=42, after=0)
    set_run_font(p.add_run("Bùi Hải Đường"), bold=True)

    doc.save(OUTPUT)
    print(OUTPUT)


if __name__ == "__main__":
    build_document()
