from pathlib import Path

from docx import Document
from docx.enum.table import WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor


ROOT = Path(__file__).resolve().parents[1]
OUT_DIR = ROOT / "artifacts" / "bao-cao-tien-do-tuan-6-den-10"
WORK_DIR = OUT_DIR / "work"
OUT_DIR.mkdir(parents=True, exist_ok=True)
WORK_DIR.mkdir(parents=True, exist_ok=True)
OUTPUT = WORK_DIR / "Bao-cao-tien-do-tuan-6-den-10-draft.docx"

NAVY = "17365D"
PALE_BLUE = "EAF2F8"
LIGHT_GRAY = "F5F7FA"
GRID = "D9D9D9"
NOTE = "9C5700"


def set_run_font(run, size=12, bold=None, italic=None, color="000000"):
    name = "Times New Roman"
    run.font.name = name
    rpr = run._element.get_or_add_rPr()
    for key in ("w:ascii", "w:hAnsi", "w:eastAsia"):
        rpr.rFonts.set(qn(key), name)
    run.font.size = Pt(size)
    run.font.color.rgb = RGBColor.from_string(color)
    if bold is not None:
        run.bold = bold
    if italic is not None:
        run.italic = italic


def format_paragraph(p, align=None, before=0, after=6, line=1.2):
    if align is not None:
        p.alignment = align
    p.paragraph_format.space_before = Pt(before)
    p.paragraph_format.space_after = Pt(after)
    p.paragraph_format.line_spacing = line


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
    for name, value in (("top", top), ("start", start), ("bottom", bottom), ("end", end)):
        node = tc_mar.find(qn(f"w:{name}"))
        if node is None:
            node = OxmlElement(f"w:{name}")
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


def set_repeat_header(row):
    tr_pr = row._tr.get_or_add_trPr()
    node = OxmlElement("w:tblHeader")
    node.set(qn("w:val"), "true")
    tr_pr.append(node)


def add_page_number(p):
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run("Trang ")
    set_run_font(run, size=10)
    begin = OxmlElement("w:fldChar")
    begin.set(qn("w:fldCharType"), "begin")
    instruction = OxmlElement("w:instrText")
    instruction.set(qn("xml:space"), "preserve")
    instruction.text = "PAGE"
    end = OxmlElement("w:fldChar")
    end.set(qn("w:fldCharType"), "end")
    run._r.extend([begin, instruction, end])


def add_heading(doc, text, level=1):
    p = doc.add_paragraph(style=f"Heading {level}")
    format_paragraph(p, before=8, after=5)
    p.paragraph_format.keep_with_next = True
    set_run_font(p.add_run(text), size=15 if level == 1 else 13, bold=True)
    return p


def add_body(doc, text, bold_lead=None, after=6):
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=after)
    if bold_lead and text.startswith(bold_lead):
        set_run_font(p.add_run(bold_lead), bold=True)
        set_run_font(p.add_run(text[len(bold_lead):]))
    else:
        set_run_font(p.add_run(text))
    return p


def add_bullet(doc, text):
    p = doc.add_paragraph(style="List Bullet")
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=3)
    set_run_font(p.add_run(text))
    return p


def add_image_note(doc, number, instruction, caption):
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=8, after=3, line=1.15)
    p.paragraph_format.keep_with_next = True
    set_run_font(
        p.add_run(f"[CHÈN HÌNH {number}: {instruction}]"),
        size=11,
        bold=True,
        italic=True,
        color=NOTE,
    )
    cap = doc.add_paragraph()
    format_paragraph(cap, align=WD_ALIGN_PARAGRAPH.CENTER, after=10)
    set_run_font(
        cap.add_run(f"Chú thích đề xuất: Hình {number}. {caption}"),
        size=11,
        italic=True,
        color="595959",
    )


def add_week_table(doc, plan, completed, result, status):
    table = doc.add_table(rows=4, cols=2)
    table.autofit = False
    rows = [
        ("Theo kế hoạch", plan),
        ("Đã thực hiện", completed),
        ("Kết quả", result),
        ("Trạng thái", status),
    ]
    for index, (label, value) in enumerate(rows):
        left, right = table.rows[index].cells
        left.width = Inches(1.35)
        right.width = Inches(5.15)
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
    spacer = doc.add_paragraph()
    spacer.paragraph_format.space_after = Pt(0)


def configure_document():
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
    for name in ("Title", "Heading 1", "Heading 2"):
        style = doc.styles[name]
        style.font.name = "Times New Roman"
        style._element.rPr.rFonts.set(qn("w:ascii"), "Times New Roman")
        style._element.rPr.rFonts.set(qn("w:hAnsi"), "Times New Roman")
        style.font.color.rgb = RGBColor(0, 0, 0)
    add_page_number(section.footer.paragraphs[0])
    return doc


def add_cover(doc):
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=2)
    set_run_font(p.add_run("TRƯỜNG ĐẠI HỌC TÀI NGUYÊN VÀ MÔI TRƯỜNG TP HỒ CHÍ MINH"), size=13, bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=42)
    set_run_font(p.add_run("KHOA CÔNG NGHỆ THÔNG TIN"), size=13, bold=True)

    p = doc.add_paragraph(style="Title")
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=24, after=12)
    set_run_font(p.add_run("BÁO CÁO TIẾN ĐỘ TỪ TUẦN 6 ĐẾN TUẦN 10"), size=20, bold=True)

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
        ("Thời gian báo cáo", "Từ 28/09/2026 đến 01/11/2026"),
        ("Tình trạng cập nhật", "Đến ngày 29/10/2026"),
    ]
    table = doc.add_table(rows=len(info), cols=2)
    table.autofit = False
    set_table_borders(table, color="FFFFFF", size=0)
    for row, (label, value) in zip(table.rows, info):
        row.cells[0].width = Inches(2.15)
        row.cells[1].width = Inches(4.25)
        for cell in row.cells:
            set_cell_margins(cell, top=80, bottom=80)
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        lp = row.cells[0].paragraphs[0]
        format_paragraph(lp, after=0)
        set_run_font(lp.add_run(label + ":"), bold=True)
        rp = row.cells[1].paragraphs[0]
        format_paragraph(rp, after=0)
        set_run_font(rp.add_run(value))

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=55, after=0)
    set_run_font(p.add_run("TP. Hồ Chí Minh, tháng 10 năm 2026"))
    doc.add_page_break()


def add_summary(doc):
    add_heading(doc, "1 Tổng quan tiến độ", 1)
    add_body(
        doc,
        "Báo cáo trình bày kết quả thực hiện đề tài từ Tuần 6 đến Tuần 10. Giai đoạn này tập trung xây dựng chức năng sản phẩm, quy trình mua hàng, các tiện ích phía khách hàng, quản lý kho theo lô và bước đầu hoàn thiện nhập xuất kho bằng mã vạch. Đến ngày 29/10/2026, nội dung Tuần 6 đến Tuần 9 đã hoàn thành; Tuần 10 đang được kiểm thử và hoàn thiện theo đúng thời hạn 01/11/2026.",
    )

    table = doc.add_table(rows=1, cols=5)
    table.autofit = False
    widths = [0.65, 1.25, 3.05, 0.95, 0.7]
    headers = ["Tuần", "Thời gian", "Nội dung chính", "Trạng thái", "Tiến độ"]
    for i, (cell, header) in enumerate(zip(table.rows[0].cells, headers)):
        cell.width = Inches(widths[i])
        set_cell_shading(cell, NAVY)
        set_cell_margins(cell, top=100, bottom=100)
        cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        p = cell.paragraphs[0]
        format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=0)
        set_run_font(p.add_run(header), size=10.5, bold=True, color="FFFFFF")
    set_repeat_header(table.rows[0])

    rows = [
        ("6", "28/09–04/10", "Quản lý, tìm kiếm và hiển thị sản phẩm", "Hoàn thành", "100%"),
        ("7", "05/10–11/10", "Giỏ hàng, đặt hàng, thanh toán, theo dõi đơn", "Hoàn thành", "100%"),
        ("8", "12/10–18/10", "Đơn hàng, mã giảm giá, đánh giá, yêu thích", "Hoàn thành", "100%"),
        ("9", "19/10–25/10", "Kho, nhà cung cấp, lô, tồn và lịch sử", "Hoàn thành", "100%"),
        ("10", "26/10–01/11", "Phiếu nhập, phiếu xuất và quét mã vạch", "Đang hoàn thiện", "85%"),
    ]
    for row_index, values in enumerate(rows):
        cells = table.add_row().cells
        for i, (cell, value) in enumerate(zip(cells, values)):
            cell.width = Inches(widths[i])
            if row_index % 2:
                set_cell_shading(cell, PALE_BLUE)
            set_cell_margins(cell, top=100, bottom=100)
            cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
            p = cell.paragraphs[0]
            format_paragraph(p, align=WD_ALIGN_PARAGRAPH.LEFT if i == 2 else WD_ALIGN_PARAGRAPH.CENTER, after=0, line=1.05)
            set_run_font(p.add_run(value), size=10.5, bold=(i == 4))
    set_table_borders(table)
    add_body(doc, "Tiến độ chung: Khoảng 97% khối lượng công việc theo kế hoạch từ Tuần 6 đến Tuần 10 đã được thực hiện.", bold_lead="Tiến độ chung:")
    doc.add_page_break()


def add_week_6(doc):
    add_heading(doc, "2 Tuần 6 từ 28 09 đến 04 10 2026", 1)
    add_week_table(
        doc,
        "Xây dựng chức năng quản lý sản phẩm, hình ảnh, giá bán, loại da, công dụng, tìm kiếm và lọc sản phẩm.",
        "Đã xây dựng chức năng thêm, sửa, xóa mềm và tìm kiếm sản phẩm trong khu vực quản trị. Sản phẩm được liên kết với danh mục, thương hiệu, loại da, công dụng, thành phần và nhiều hình ảnh. Phía khách hàng đã có trang danh sách, trang chi tiết, tìm kiếm, lọc và sắp xếp sản phẩm.",
        "Hoàn thiện nhóm chức năng quản lý và hiển thị sản phẩm, tạo nền tảng dữ liệu cho giỏ hàng và tư vấn mỹ phẩm.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "2 1 Kết quả thực hiện", 2)
    for text in (
        "Quản trị viên có thể tạo, chỉnh sửa, tìm kiếm và ngừng kinh doanh sản phẩm bằng cơ chế xóa mềm.",
        "Thông tin sản phẩm gồm mã sản phẩm, mã vạch, giá bán, giá khuyến mãi, danh mục, thương hiệu và thông tin mỹ phẩm.",
        "Hỗ trợ gán loại da, công dụng, thành phần và quản lý nhiều hình ảnh cho mỗi sản phẩm.",
        "Khách hàng có thể tìm kiếm, lọc, sắp xếp và xem thông tin chi tiết sản phẩm.",
    ):
        add_bullet(doc, text)
    add_image_note(doc, 1, "Chụp màn hình danh sách và biểu mẫu tạo hoặc chỉnh sửa sản phẩm trong khu vực quản trị", "Chức năng quản lý sản phẩm của quản trị viên")
    add_image_note(doc, 2, "Chụp trang danh sách sản phẩm có tìm kiếm, bộ lọc và trang chi tiết sản phẩm", "Chức năng tìm kiếm, lọc và xem sản phẩm phía khách hàng")
    doc.add_page_break()


def add_week_7(doc):
    add_heading(doc, "3 Tuần 7 từ 05 10 đến 11 10 2026", 1)
    add_week_table(
        doc,
        "Xây dựng giỏ hàng, đặt hàng, chi tiết đơn hàng, địa chỉ giao hàng, thanh toán và theo dõi trạng thái đơn hàng.",
        "Đã xây dựng chức năng thêm, cập nhật và xóa sản phẩm trong giỏ hàng, đồng thời kiểm tra tồn khả dụng. Quy trình đặt hàng hỗ trợ địa chỉ giao hàng, kiểm tra giá và tồn kho, tạo đơn, thanh toán COD hoặc PayOS. Khách hàng có thể xem danh sách, chi tiết và trạng thái đơn hàng của mình.",
        "Hoàn thiện quy trình mua hàng cơ bản từ giỏ hàng đến tạo đơn và theo dõi đơn hàng.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "3 1 Kết quả thực hiện", 2)
    for text in (
        "Giỏ hàng kiểm tra số lượng yêu cầu không vượt quá tồn kho còn hạn sử dụng.",
        "Khách hàng có thể chọn hoặc cập nhật địa chỉ giao hàng trước khi đặt đơn.",
        "Hệ thống kiểm tra lại giá, tồn kho và dữ liệu thanh toán khi tạo đơn hàng.",
        "Hỗ trợ thanh toán khi nhận hàng và tạo liên kết thanh toán PayOS.",
        "Khách hàng có thể xem chi tiết, theo dõi và hủy đơn khi trạng thái cho phép.",
    ):
        add_bullet(doc, text)
    add_image_note(doc, 3, "Chụp trang giỏ hàng có sản phẩm, số lượng và tổng tiền", "Giao diện quản lý giỏ hàng")
    add_image_note(doc, 4, "Chụp trang đặt hàng có địa chỉ, phương thức thanh toán COD hoặc PayOS", "Quy trình đặt hàng và lựa chọn thanh toán")
    add_image_note(doc, 5, "Chụp trang đơn hàng của tôi và trang chi tiết đơn", "Chức năng theo dõi trạng thái đơn hàng")
    doc.add_page_break()


def add_week_8(doc):
    add_heading(doc, "4 Tuần 8 từ 12 10 đến 18 10 2026", 1)
    add_week_table(
        doc,
        "Hoàn thiện quản lý đơn hàng, mã giảm giá, đánh giá sản phẩm, sản phẩm yêu thích và các chức năng phía khách hàng.",
        "Đã xây dựng màn hình quản trị danh sách và chi tiết đơn hàng, cập nhật trạng thái theo quy trình xử lý. Đã hoàn thiện quản lý mã giảm giá, kiểm tra điều kiện áp dụng khi đặt hàng, danh sách sản phẩm yêu thích và đánh giá sản phẩm sau khi đơn đã giao.",
        "Hoàn thiện các tiện ích hỗ trợ mua hàng và chức năng quản trị đơn hàng.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "4 1 Kết quả thực hiện", 2)
    for text in (
        "Quản trị viên có thể tra cứu, xem chi tiết và cập nhật trạng thái đơn hàng.",
        "Mã giảm giá hỗ trợ giảm theo phần trăm hoặc số tiền, thời hạn, đơn tối thiểu, mức giảm tối đa và giới hạn lượt dùng.",
        "Khách hàng có thể thêm hoặc xóa sản phẩm trong danh sách yêu thích.",
        "Chỉ khách đã mua sản phẩm trong đơn đã giao và chưa đánh giá mới được gửi đánh giá từ một đến năm sao.",
        "Quản trị viên có thể theo dõi và ẩn hoặc hiển thị đánh giá.",
    ):
        add_bullet(doc, text)
    add_image_note(doc, 6, "Chụp danh sách đơn hàng và màn hình chi tiết đơn trong khu vực quản trị", "Chức năng quản lý và xử lý đơn hàng")
    add_image_note(doc, 7, "Chụp màn hình quản lý mã giảm giá và phần áp dụng mã tại trang đặt hàng", "Chức năng tạo và áp dụng mã giảm giá")
    add_image_note(doc, 8, "Chụp trang sản phẩm yêu thích hoặc khu vực đánh giá sản phẩm", "Chức năng sản phẩm yêu thích và đánh giá")
    doc.add_page_break()


def add_week_9(doc):
    add_heading(doc, "5 Tuần 9 từ 19 10 đến 25 10 2026", 1)
    add_week_table(
        doc,
        "Xây dựng phân hệ kho gồm nhà cung cấp, kho hàng, lô sản phẩm, tồn kho và lịch sử biến động số lượng.",
        "Đã xây dựng dữ liệu nhà cung cấp, kho, lô sản phẩm, ngày sản xuất, hạn dùng và số lượng tồn theo từng kho và lô. Đã hoàn thiện màn hình tổng quan tồn kho, tra cứu theo sản phẩm và lịch sử tăng, giảm hoặc điều chỉnh tồn kho.",
        "Hình thành phân hệ quản lý kho theo lô và hạn dùng, làm cơ sở cho nhập kho, xuất kho và kiểm kê.",
        "Hoàn thành 100%.",
    )
    add_heading(doc, "5 1 Kết quả thực hiện", 2)
    for text in (
        "Mỗi sản phẩm có thể có nhiều lô với ngày sản xuất và hạn dùng khác nhau.",
        "Số lượng tồn được quản lý theo cặp kho và lô sản phẩm.",
        "Màn hình tồn kho tổng hợp hỗ trợ tìm kiếm sản phẩm và theo dõi số lượng hiện có.",
        "Lịch sử tồn kho lưu loại biến động, số lượng, chứng từ liên quan, thời điểm và người thực hiện.",
        "Dữ liệu kho không bị cập nhật trực tiếp nếu chưa có nghiệp vụ hoặc chứng từ hợp lệ.",
    ):
        add_bullet(doc, text)
    add_image_note(doc, 9, "Chụp màn hình quản lý lô sản phẩm có số lô, ngày sản xuất và hạn dùng", "Chức năng quản lý lô sản phẩm")
    add_image_note(doc, 10, "Chụp trang tổng quan tồn kho theo sản phẩm, kho và lô", "Chức năng theo dõi số lượng tồn kho")
    add_image_note(doc, 11, "Chụp trang lịch sử tồn kho có loại biến động và chứng từ", "Lịch sử biến động số lượng tồn kho")
    doc.add_page_break()


def add_week_10(doc):
    add_heading(doc, "6 Tuần 10 từ 26 10 đến 01 11 2026", 1)
    add_week_table(
        doc,
        "Xây dựng phiếu nhập, phiếu xuất; tích hợp quét mã vạch bằng camera và máy quét USB để nhận diện, đối chiếu sản phẩm.",
        "Đã xây dựng danh sách và biểu mẫu tạo phiếu nhập, phiếu xuất; kiểm tra sản phẩm, kho, lô, số lượng và cập nhật lịch sử tồn kho trong giao dịch. Đã tích hợp tra cứu sản phẩm theo mã vạch và giao diện quét bằng camera hoặc máy quét USB. Hiện đang kiểm thử các trường hợp mã không hợp lệ, thiếu tồn, lô hết hạn và quy trình xuất kho theo đơn hàng.",
        "Chức năng chính đã được cài đặt; còn hoàn thiện kiểm thử tích hợp và thao tác thực tế với thiết bị quét.",
        "Đang thực hiện, đạt khoảng 85% tại ngày 29/10/2026.",
    )
    add_heading(doc, "6 1 Kết quả thực hiện", 2)
    for text in (
        "Phiếu nhập lưu nhà cung cấp, kho, sản phẩm, lô, số lượng và giá nhập.",
        "Phiếu xuất kiểm tra tồn khả dụng và hỗ trợ xuất kho theo đơn hàng.",
        "Hệ thống tra cứu mã vạch trong cơ sở dữ liệu và hiển thị đúng thông tin sản phẩm.",
        "Camera điện thoại sử dụng thư viện ZXing Browser; máy quét USB nhập mã theo cơ chế bàn phím HID.",
        "Các thao tác tăng hoặc giảm tồn kho được thực hiện trong giao dịch và ghi lịch sử tương ứng.",
        "Dự án được kiểm tra biên dịch thành công với 0 cảnh báo và 0 lỗi.",
    ):
        add_bullet(doc, text)
    add_image_note(doc, 12, "Chụp biểu mẫu tạo phiếu nhập có sản phẩm, lô và số lượng", "Chức năng lập phiếu nhập kho")
    add_image_note(doc, 13, "Chụp biểu mẫu phiếu xuất hoặc màn hình xuất kho theo đơn hàng", "Chức năng lập phiếu xuất kho")
    add_image_note(doc, 14, "Chụp giao diện quét mã vạch bằng camera hoặc máy quét USB và kết quả nhận diện", "Chức năng nhận diện và đối chiếu sản phẩm bằng mã vạch")
    add_image_note(doc, 15, "Chụp cửa sổ Build Output hiển thị Build succeeded, 0 Warning, 0 Error", "Kết quả kiểm tra biên dịch dự án ngày 29/10/2026")
    doc.add_page_break()


def add_conclusion(doc):
    add_heading(doc, "7 Đánh giá chung", 1)
    add_body(doc, "Kết quả: Từ Tuần 6 đến Tuần 9, đề tài đã hoàn thành các chức năng sản phẩm, mua hàng, quản lý đơn và nền tảng quản lý kho. Tuần 10 đã hoàn thành phần cài đặt chính của nhập kho, xuất kho và quét mã vạch; công việc còn lại là kiểm thử tích hợp, sửa lỗi thao tác và xác nhận hoạt động với thiết bị thực tế.", bold_lead="Kết quả:")
    add_body(doc, "Khó khăn: Các nghiệp vụ đặt hàng và kho có liên hệ chặt chẽ với tồn khả dụng, lô sản phẩm, hạn dùng, trạng thái đơn và thanh toán. Nếu cập nhật từng phần rời rạc có thể làm dữ liệu không nhất quán. Quét mã vạch bằng camera còn phụ thuộc ánh sáng, quyền truy cập camera và chất lượng mã.", bold_lead="Khó khăn:")
    add_body(doc, "Hướng xử lý: Các thao tác tạo đơn, nhập kho và xuất kho được đặt trong transaction; dữ liệu được kiểm tra lại ở service trước khi lưu. Quy trình quét mã vạch có thông báo rõ khi mã không hợp lệ và vẫn hỗ trợ máy quét USB để giảm phụ thuộc vào camera.", bold_lead="Hướng xử lý:")

    add_heading(doc, "8 Kế hoạch Tuần 11", 1)
    add_body(doc, "Trong Tuần 11 từ 02/11 đến 08/11/2026, đề tài tiếp tục hoàn thiện quy trình nhập xuất, kiểm kê và dashboard; tích hợp ESP32-S3 nhận trạng thái tra cứu từ API và báo hiệu bằng LED RGB. Đồng thời thực hiện kiểm thử với mã hợp lệ, mã không hợp lệ, thiếu tồn và sản phẩm hết hạn.")

    add_heading(doc, "9 Danh sách hình cần bổ sung", 1)
    captions = [
        "Hình 1: Quản lý sản phẩm trong khu vực quản trị.",
        "Hình 2: Tìm kiếm, lọc và xem chi tiết sản phẩm.",
        "Hình 3: Giao diện giỏ hàng.",
        "Hình 4: Quy trình đặt hàng và thanh toán.",
        "Hình 5: Theo dõi đơn hàng của khách hàng.",
        "Hình 6: Quản lý đơn hàng phía quản trị.",
        "Hình 7: Quản lý và áp dụng mã giảm giá.",
        "Hình 8: Sản phẩm yêu thích hoặc đánh giá.",
        "Hình 9: Quản lý lô sản phẩm.",
        "Hình 10: Tổng quan tồn kho.",
        "Hình 11: Lịch sử biến động tồn kho.",
        "Hình 12: Lập phiếu nhập kho.",
        "Hình 13: Lập phiếu xuất kho.",
        "Hình 14: Quét và nhận diện mã vạch.",
        "Hình 15: Kết quả build dự án.",
    ]
    for caption in captions:
        add_bullet(doc, caption)

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.RIGHT, before=24, after=3)
    set_run_font(p.add_run("Sinh viên thực hiện"), bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.RIGHT, before=42, after=0)
    set_run_font(p.add_run("Bùi Hải Đường"), bold=True)


def main():
    doc = configure_document()
    add_cover(doc)
    add_summary(doc)
    add_week_6(doc)
    add_week_7(doc)
    add_week_8(doc)
    add_week_9(doc)
    add_week_10(doc)
    add_conclusion(doc)
    doc.save(OUTPUT)
    print(OUTPUT)


if __name__ == "__main__":
    main()
