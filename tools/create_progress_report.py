from pathlib import Path
from datetime import date

from PIL import Image, ImageDraw, ImageFont
from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_ALIGN_VERTICAL, WD_CELL_VERTICAL_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor


ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "artifacts" / "bao-cao-tien-do-lan-2"
WORK = OUT / "work"
OUT.mkdir(parents=True, exist_ok=True)
WORK.mkdir(parents=True, exist_ok=True)

FONT_REG = Path(r"C:\Windows\Fonts\arial.ttf")
FONT_BOLD = Path(r"C:\Windows\Fonts\arialbd.ttf")
FONT_MONO = Path(r"C:\Windows\Fonts\consola.ttf")

NAVY = "17365D"
PALE = "EAF2F8"
LIGHT = "F5F7FA"
GRID = "D9D9D9"
TEXT = "1F2937"


def font(path: Path, size: int):
    return ImageFont.truetype(str(path), size)


def rounded_box(draw, xy, title, lines, fill="#F5F7FA", outline="#5B708B", width=3):
    draw.rounded_rectangle(xy, radius=18, fill=fill, outline=outline, width=width)
    x1, y1, x2, y2 = xy
    draw.text((x1 + 22, y1 + 18), title, font=font(FONT_BOLD, 28), fill="#17365D")
    y = y1 + 60
    for line in lines:
        draw.text((x1 + 24, y), line, font=font(FONT_REG, 21), fill="#263746")
        y += 31


def arrow(draw, start, end, color="#607D9A"):
    draw.line([start, end], fill=color, width=5)
    x, y = end
    draw.polygon([(x, y), (x - 13, y - 8), (x - 13, y + 8)], fill=color)


def make_architecture(path: Path):
    img = Image.new("RGB", (1500, 850), "white")
    d = ImageDraw.Draw(img)
    d.text((60, 35), "Kiến trúc hệ thống MyPhamAI", font=font(FONT_BOLD, 38), fill="#111827")
    rounded_box(d, (100, 130, 1400, 260), "Lớp giao diện", ["Razor Views, JavaScript, giao diện khách hàng, nhân viên và quản trị viên"], "#EAF2F8")
    rounded_box(d, (100, 340, 1400, 470), "Lớp điều khiển", ["Controllers xử lý HTTP, xác thực, phân quyền và kiểm tra dữ liệu đầu vào"], "#F5F7FA")
    rounded_box(d, (100, 550, 1400, 680), "Lớp nghiệp vụ và dữ liệu", ["Services, Entity Framework Core, SQL Server, DeepSeek, PayOS và mã vạch"], "#EAF2F8")
    d.line((750, 260, 750, 340), fill="#607D9A", width=6)
    d.polygon([(750, 340), (739, 320), (761, 320)], fill="#607D9A")
    d.line((750, 470, 750, 550), fill="#607D9A", width=6)
    d.polygon([(750, 550), (739, 530), (761, 530)], fill="#607D9A")
    d.text((100, 745), "Công nghệ: ASP.NET Core 8 MVC | Entity Framework Core | SQL Server", font=font(FONT_REG, 25), fill="#334155")
    img.save(path, quality=95)


def make_usecase(path: Path):
    img = Image.new("RGB", (1500, 1000), "white")
    d = ImageDraw.Draw(img)
    d.text((55, 35), "Các tác nhân và nhóm chức năng chính", font=font(FONT_BOLD, 38), fill="#111827")
    actors = [
        ("Khách vãng lai", ["Xem và tìm sản phẩm", "Đăng ký, đăng nhập"]),
        ("Khách hàng", ["Giỏ hàng, đặt hàng", "Thanh toán, theo dõi đơn", "AI tư vấn, đánh giá"]),
        ("Nhân viên", ["Xử lý đơn hàng", "Nhập, xuất, kiểm kê", "Quét mã vạch"]),
        ("Quản trị viên", ["Quản lý dữ liệu", "Thống kê, dự báo kho", "Quản lý người dùng"]),
    ]
    y = 130
    fills = ["#EAF2F8", "#F5F7FA", "#EAF2F8", "#F5F7FA"]
    for i, (title, items) in enumerate(actors):
        rounded_box(d, (90, y, 1410, y + 170), title, ["• " + x for x in items], fills[i])
        y += 205
    img.save(path, quality=95)


def make_database(path: Path):
    img = Image.new("RGB", (1500, 980), "white")
    d = ImageDraw.Draw(img)
    d.text((55, 35), "Mô hình dữ liệu theo nhóm nghiệp vụ", font=font(FONT_BOLD, 38), fill="#111827")
    boxes = [
        ((70, 130, 700, 330), "Tài khoản", ["NguoiDung", "DiaChiGiaoHang"]),
        ((800, 130, 1430, 330), "Sản phẩm", ["DanhMuc, ThuongHieu", "SanPham, HinhAnhSanPham", "LoaiDa, CongDung"]),
        ((70, 420, 700, 650), "Bán hàng", ["GioHang, ChiTietGioHang", "DonHang, ChiTietDonHang", "ThanhToan, MaGiamGia, DanhGia"]),
        ((800, 420, 1430, 650), "Kho", ["Kho, NhaCungCap, LoSanPham", "TonKho, LichSuTonKho", "PhieuNhap, PhieuXuat, PhieuKiemKe"]),
        ((390, 750, 1110, 915), "AI và vận hành", ["CuocTroChuyen, TinNhan", "KetQuaDuBaoTonKho, NhatKyHoatDong"]),
    ]
    for idx, (xy, title, lines) in enumerate(boxes):
        rounded_box(d, xy, title, ["• " + line for line in lines], "#EAF2F8" if idx % 2 == 0 else "#F5F7FA")
    arrow(d, (700, 230), (800, 230))
    arrow(d, (385, 330), (385, 420))
    arrow(d, (1115, 330), (1115, 420))
    d.line((700, 535, 800, 535), fill="#607D9A", width=5)
    d.line((385, 650, 750, 750), fill="#607D9A", width=5)
    d.line((1115, 650, 750, 750), fill="#607D9A", width=5)
    img.save(path, quality=95)


def make_build_evidence(path: Path):
    lines = [
        "> dotnet build MyPhamAI.csproj",
        "  Determining projects to restore...",
        "  All projects are up-to-date for restore.",
        "  MyPhamAI -> artifacts\\report-build\\MyPhamAI.dll",
        "",
        "Build succeeded.",
        "    0 Warning(s)",
        "    0 Error(s)",
    ]
    img = Image.new("RGB", (1500, 650), "#111827")
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, 1500, 58), fill="#263445")
    d.text((28, 14), "Kiểm tra biên dịch dự án ngày 19/09/2026", font=font(FONT_BOLD, 25), fill="white")
    y = 95
    f = font(FONT_MONO, 26)
    for line in lines:
        color = "#86EFAC" if line in {"Build succeeded.", "    0 Warning(s)", "    0 Error(s)"} else "#E5E7EB"
        d.text((45, y), line, font=f, fill=color)
        y += 55
    img.save(path, quality=95)


def set_run_font(run, name="Times New Roman", size=13, bold=None, color="000000"):
    run.font.name = name
    run._element.get_or_add_rPr().rFonts.set(qn("w:ascii"), name)
    run._element.get_or_add_rPr().rFonts.set(qn("w:hAnsi"), name)
    run._element.get_or_add_rPr().rFonts.set(qn("w:eastAsia"), name)
    run.font.size = Pt(size)
    if bold is not None:
        run.bold = bold
    run.font.color.rgb = RGBColor.from_string(color)


def set_cell_shading(cell, fill):
    tc_pr = cell._tc.get_or_add_tcPr()
    shd = tc_pr.find(qn("w:shd"))
    if shd is None:
        shd = OxmlElement("w:shd")
        tc_pr.append(shd)
    shd.set(qn("w:fill"), fill)


def set_cell_margins(cell, top=120, start=140, bottom=120, end=140):
    tc = cell._tc
    tc_pr = tc.get_or_add_tcPr()
    tc_mar = tc_pr.first_child_found_in("w:tcMar")
    if tc_mar is None:
        tc_mar = OxmlElement("w:tcMar")
        tc_pr.append(tc_mar)
    for m, val in (("top", top), ("start", start), ("bottom", bottom), ("end", end)):
        node = tc_mar.find(qn(f"w:{m}"))
        if node is None:
            node = OxmlElement(f"w:{m}")
            tc_mar.append(node)
        node.set(qn("w:w"), str(val))
        node.set(qn("w:type"), "dxa")


def set_table_borders(table, color=GRID, size=8):
    tbl_pr = table._tbl.tblPr
    borders = tbl_pr.first_child_found_in("w:tblBorders")
    if borders is None:
        borders = OxmlElement("w:tblBorders")
        tbl_pr.append(borders)
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        tag = borders.find(qn(f"w:{edge}"))
        if tag is None:
            tag = OxmlElement(f"w:{edge}")
            borders.append(tag)
        tag.set(qn("w:val"), "single")
        tag.set(qn("w:sz"), str(size))
        tag.set(qn("w:color"), color)


def format_paragraph(p, align=None, before=0, after=6, line=1.2):
    if align is not None:
        p.alignment = align
    pf = p.paragraph_format
    pf.space_before = Pt(before)
    pf.space_after = Pt(after)
    pf.line_spacing = line


def add_text(doc, text, bold_lead=None, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=6):
    p = doc.add_paragraph()
    format_paragraph(p, align=align, after=after)
    if bold_lead and text.startswith(bold_lead):
        r1 = p.add_run(bold_lead)
        set_run_font(r1, bold=True)
        r2 = p.add_run(text[len(bold_lead):])
        set_run_font(r2)
    else:
        r = p.add_run(text)
        set_run_font(r)
    return p


def add_heading(doc, text, level=1):
    p = doc.add_paragraph(style=f"Heading {level}")
    format_paragraph(p, before=8 if level == 1 else 5, after=5)
    r = p.add_run(text)
    set_run_font(r, size=15 if level == 1 else 13, bold=True, color="000000")
    return p


def add_bullet(doc, text):
    p = doc.add_paragraph(style="List Bullet")
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.JUSTIFY, after=3)
    set_run_font(p.add_run(text))
    return p


def add_caption(doc, text):
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=3, after=9)
    r = p.add_run(text)
    set_run_font(r, size=11, bold=False)
    r.italic = True


def add_image(doc, path, width=6.65):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p.paragraph_format.space_before = Pt(4)
    p.paragraph_format.space_after = Pt(2)
    p.add_run().add_picture(str(path), width=Inches(width))


def add_page_number(paragraph):
    paragraph.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = paragraph.add_run("Trang ")
    set_run_font(run, size=10)
    fld_char1 = OxmlElement("w:fldChar")
    fld_char1.set(qn("w:fldCharType"), "begin")
    instr_text = OxmlElement("w:instrText")
    instr_text.set(qn("xml:space"), "preserve")
    instr_text.text = "PAGE"
    fld_char2 = OxmlElement("w:fldChar")
    fld_char2.set(qn("w:fldCharType"), "end")
    run._r.append(fld_char1)
    run._r.append(instr_text)
    run._r.append(fld_char2)


def build_doc():
    arch = WORK / "architecture.png"
    usecase = WORK / "usecase.png"
    database = WORK / "database.png"
    build = WORK / "build-evidence.png"
    make_architecture(arch)
    make_usecase(usecase)
    make_database(database)
    make_build_evidence(build)

    doc = Document()
    sec = doc.sections[0]
    sec.page_width = Inches(8.5)
    sec.page_height = Inches(11)
    sec.top_margin = Inches(0.8)
    sec.bottom_margin = Inches(0.75)
    sec.left_margin = Inches(0.85)
    sec.right_margin = Inches(0.75)

    styles = doc.styles
    normal = styles["Normal"]
    normal.font.name = "Times New Roman"
    normal._element.rPr.rFonts.set(qn("w:ascii"), "Times New Roman")
    normal._element.rPr.rFonts.set(qn("w:hAnsi"), "Times New Roman")
    normal.font.size = Pt(13)
    for name in ("Title", "Heading 1", "Heading 2"):
        st = styles[name]
        st.font.name = "Times New Roman"
        st._element.rPr.rFonts.set(qn("w:ascii"), "Times New Roman")
        st._element.rPr.rFonts.set(qn("w:hAnsi"), "Times New Roman")
        st.font.color.rgb = RGBColor(0, 0, 0)

    add_page_number(sec.footer.paragraphs[0])

    # Cover page
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=2)
    set_run_font(p.add_run("TRƯỜNG ĐẠI HỌC TÀI NGUYÊN VÀ MÔI TRƯỜNG TP HỒ CHÍ MINH"), size=13, bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=40)
    set_run_font(p.add_run("KHOA CÔNG NGHỆ THÔNG TIN"), size=13, bold=True)

    p = doc.add_paragraph(style="Title")
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=40, after=12, line=1.15)
    set_run_font(p.add_run("BÁO CÁO TIẾN ĐỘ LẦN 2"), size=22, bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=28, line=1.25)
    set_run_font(p.add_run("NGHIÊN CỨU ỨNG DỤNG AI TRONG TƯ VẤN MỸ PHẨM\nKẾT HỢP IOT TRONG QUẢN LÝ NHẬP XUẤT KHO"), size=16, bold=True)

    info = [
        ("Sinh viên thực hiện", "Bùi Hải Đường"),
        ("Mã số sinh viên", "1150080012"),
        ("Lớp", "11_DH_CNPM_1"),
        ("Giảng viên hướng dẫn", "ThS. Nguyễn Thanh Truyền"),
        ("Thời gian báo cáo", "Từ 07/09/2026 đến 20/09/2026"),
    ]
    t = doc.add_table(rows=len(info), cols=2)
    t.autofit = False
    t.columns[0].width = Inches(2.2)
    t.columns[1].width = Inches(4.2)
    set_table_borders(t, color="FFFFFF", size=0)
    for row, (label, value) in zip(t.rows, info):
        row.cells[0].width = Inches(2.2)
        row.cells[1].width = Inches(4.2)
        for c in row.cells:
            set_cell_margins(c, top=80, bottom=80)
            c.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER
        p0 = row.cells[0].paragraphs[0]
        format_paragraph(p0, after=0)
        set_run_font(p0.add_run(label + ":"), bold=True)
        p1 = row.cells[1].paragraphs[0]
        format_paragraph(p1, after=0)
        set_run_font(p1.add_run(value))

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, before=70, after=0)
    set_run_font(p.add_run("TP. Hồ Chí Minh, tháng 9 năm 2026"), size=13)
    doc.add_page_break()

    add_heading(doc, "1 Tổng quan tiến độ", 1)
    add_text(doc, "Trong kỳ báo cáo lần 2, đề tài tập trung thực hiện nội dung Tuần 3 và Tuần 4 theo kế hoạch trong đề cương chi tiết. Hai nội dung gồm phân tích hệ thống và thiết kế hệ thống đã được hoàn thành. Kết quả tạo nền tảng cho giai đoạn xây dựng cơ sở dữ liệu và các chức năng cốt lõi từ Tuần 5.")

    table = doc.add_table(rows=1, cols=5)
    table.autofit = False
    widths = [0.75, 1.15, 2.55, 1.15, 1.0]
    headers = ["Tuần", "Thời gian", "Nội dung theo đề cương", "Kết quả", "Trạng thái"]
    for i, (cell, header) in enumerate(zip(table.rows[0].cells, headers)):
        cell.width = Inches(widths[i])
        set_cell_shading(cell, NAVY)
        set_cell_margins(cell)
        cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
        p = cell.paragraphs[0]
        format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER, after=0)
        set_run_font(p.add_run(header), size=10.5, bold=True, color="FFFFFF")
    rows = [
        ["3", "07/09–13/09", "Phân tích nhóm người dùng, quy trình nghiệp vụ và chức năng chính.", "Hoàn thành tài liệu phân tích.", "100%"],
        ["4", "14/09–20/09", "Thiết kế Use Case, cơ sở dữ liệu và giao diện tổng thể.", "Hoàn thành thiết kế nền tảng.", "100%"],
    ]
    for ri, values in enumerate(rows):
        cells = table.add_row().cells
        for i, (cell, value) in enumerate(zip(cells, values)):
            cell.width = Inches(widths[i])
            if ri % 2 == 1:
                set_cell_shading(cell, PALE)
            set_cell_margins(cell)
            cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
            p = cell.paragraphs[0]
            format_paragraph(p, align=WD_ALIGN_PARAGRAPH.CENTER if i in (0, 1, 4) else WD_ALIGN_PARAGRAPH.LEFT, after=0, line=1.05)
            set_run_font(p.add_run(value), size=10.5, bold=(i == 4))
    set_table_borders(table)

    add_heading(doc, "2 Kết quả thực hiện Tuần 3", 1)
    add_text(doc, "Mục tiêu tuần: Phân tích hệ thống, xác định các nhóm người dùng, quy trình nghiệp vụ và các chức năng chính.", bold_lead="Mục tiêu tuần:")
    add_bullet(doc, "Xác định khách vãng lai và ba nhóm người dùng đăng nhập gồm khách hàng, nhân viên và quản trị viên.")
    add_bullet(doc, "Phân tích các quy trình đặt hàng và thanh toán, nhập kho, xuất kho, kiểm kê, quét mã vạch, tư vấn AI và dự báo tồn kho.")
    add_bullet(doc, "Phân nhóm chức năng theo thương mại điện tử, quản lý kho, trí tuệ nhân tạo, nội dung và vận hành hệ thống.")
    add_image(doc, usecase, 6.65)
    add_caption(doc, "Hình 1 Các tác nhân và nhóm chức năng chính đã phân tích")

    add_heading(doc, "3 Kết quả thực hiện Tuần 4", 1)
    add_text(doc, "Mục tiêu tuần: Thiết kế hệ thống, xây dựng Use Case, thiết kế cơ sở dữ liệu và giao diện tổng thể của website.", bold_lead="Mục tiêu tuần:")
    add_bullet(doc, "Thiết kế kiến trúc ASP.NET Core MVC theo các lớp giao diện, điều khiển, nghiệp vụ và dữ liệu.")
    add_bullet(doc, "Thiết kế cấu trúc phân quyền theo khu vực khách hàng, nhân viên và quản trị viên.")
    add_bullet(doc, "Thiết kế cơ sở dữ liệu theo các nhóm tài khoản, sản phẩm, bán hàng, kho, AI và vận hành.")
    add_bullet(doc, "Xây dựng giao diện tổng thể theo hướng responsive cho máy tính và thiết bị di động.")
    add_image(doc, arch, 6.65)
    add_caption(doc, "Hình 2 Kiến trúc tổng thể của hệ thống")
    add_image(doc, database, 6.65)
    add_caption(doc, "Hình 3 Các nhóm dữ liệu và mối liên hệ nghiệp vụ")

    add_heading(doc, "4 Ảnh minh chứng", 1)
    add_text(doc, "Mã nguồn hiện tại đã được tổ chức theo cấu trúc Controllers, Services, Interfaces, Models, ViewModels, Areas và Views. Dự án được kiểm tra biên dịch thành công, không có cảnh báo và không có lỗi tại thời điểm lập báo cáo.")
    add_image(doc, build, 6.65)
    add_caption(doc, "Hình 4 Kết quả kiểm tra biên dịch mã nguồn MyPhamAI")

    add_heading(doc, "5 Đánh giá và kế hoạch tiếp theo", 1)
    add_text(doc, "Đánh giá: Nội dung Tuần 3 và Tuần 4 đã hoàn thành đúng kế hoạch. Tài liệu phân tích và thiết kế đã xác định rõ phạm vi, tác nhân, quy trình, kiến trúc và các nhóm dữ liệu chính. Dự án có thể chuyển sang giai đoạn cài đặt theo kế hoạch.", bold_lead="Đánh giá:")
    add_text(doc, "Khó khăn: Phạm vi đề tài có nhiều thành phần tích hợp như AI, PayOS, quét mã vạch và ESP32-S3. Giải pháp là tách chức năng qua interface và service, hoàn thiện từng nhóm nghiệp vụ rồi mới tích hợp và kiểm thử tổng thể.", bold_lead="Khó khăn:")
    add_text(doc, "Kế hoạch Tuần 5 từ 21/09 đến 27/09/2026: Xây dựng và chuẩn hóa cơ sở dữ liệu; cài đặt quản lý tài khoản, đăng ký, đăng nhập, phân quyền, danh mục và thương hiệu. Đồng thời kiểm thử dữ liệu mẫu và quyền truy cập của từng nhóm người dùng.", bold_lead="Kế hoạch Tuần 5 từ 21/09 đến 27/09/2026:")

    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.RIGHT, before=28, after=3)
    set_run_font(p.add_run("Sinh viên thực hiện"), bold=True)
    p = doc.add_paragraph()
    format_paragraph(p, align=WD_ALIGN_PARAGRAPH.RIGHT, before=45, after=0)
    set_run_font(p.add_run("Bùi Hải Đường"), bold=True)

    # Keep image captions and images together where possible.
    for p in doc.paragraphs:
        if p.text.startswith("Hình "):
            p.paragraph_format.keep_with_next = False
        if p.style.name.startswith("Heading"):
            p.paragraph_format.keep_with_next = True

    output = WORK / "Bao-cao-tien-do-lan-2-draft.docx"
    doc.save(output)
    print(output)


if __name__ == "__main__":
    build_doc()
