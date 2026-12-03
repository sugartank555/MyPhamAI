from pathlib import Path
import math

from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas
from reportlab.lib.colors import black, white, Color


ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "artifacts" / "so-do-quy-trinh-nhap-kho"
OUT.mkdir(parents=True, exist_ok=True)
PDF = OUT / "so-do-quy-trinh-nhap-kho-swimlane.pdf"

W, H = 900, 1700
RED = Color(0.92, 0.06, 0.06)

pdfmetrics.registerFont(TTFont("Arial", r"C:\Windows\Fonts\arial.ttf"))
pdfmetrics.registerFont(TTFont("Arial-Bold", r"C:\Windows\Fonts\arialbd.ttf"))


def y(top_y):
    return H - top_y


c = canvas.Canvas(str(PDF), pagesize=(W, H))
c.setTitle("Sơ đồ hoạt động quy trình nhập kho")
c.setAuthor("Bùi Hải Đường")


def draw_text_center(cx, top_y, lines, size=11, bold=False, leading=14):
    c.setFillColor(black)
    c.setFont("Arial-Bold" if bold else "Arial", size)
    for idx, line in enumerate(lines):
        c.drawCentredString(cx, y(top_y + idx * leading), line)


def rounded_node(cx, top_y, width, height, lines):
    left = cx - width / 2
    bottom = y(top_y + height)
    c.setStrokeColor(black)
    c.setFillColor(white)
    c.setLineWidth(0.9)
    c.roundRect(left, bottom, width, height, 12, stroke=1, fill=1)
    total = len(lines) * 14
    text_top = top_y + (height - total) / 2 + 11
    draw_text_center(cx, text_top, lines, size=10.5, leading=14)


def diamond(cx, top_y, width, height, lines):
    points = [
        (cx, y(top_y)),
        (cx + width / 2, y(top_y + height / 2)),
        (cx, y(top_y + height)),
        (cx - width / 2, y(top_y + height / 2)),
    ]
    p = c.beginPath()
    p.moveTo(*points[0])
    for point in points[1:]:
        p.lineTo(*point)
    p.close()
    c.setStrokeColor(black)
    c.setFillColor(white)
    c.setLineWidth(0.9)
    c.drawPath(p, stroke=1, fill=1)
    text_top = top_y + height / 2 - (len(lines) - 1) * 7 + 4
    draw_text_center(cx, text_top, lines, size=9.5, leading=13)


def arrow(points, label=None, label_at=None):
    c.setStrokeColor(RED)
    c.setFillColor(RED)
    c.setLineWidth(1.35)
    mapped = [(px, y(py)) for px, py in points]
    p = c.beginPath()
    p.moveTo(*mapped[0])
    for point in mapped[1:]:
        p.lineTo(*point)
    c.drawPath(p, stroke=1, fill=0)

    (x1, y1), (x2, y2) = mapped[-2], mapped[-1]
    angle = math.atan2(y2 - y1, x2 - x1)
    length = 8
    spread = math.radians(28)
    left = (x2 - length * math.cos(angle - spread), y2 - length * math.sin(angle - spread))
    right = (x2 - length * math.cos(angle + spread), y2 - length * math.sin(angle + spread))
    hp = c.beginPath()
    hp.moveTo(x2, y2)
    hp.lineTo(*left)
    hp.lineTo(*right)
    hp.close()
    c.drawPath(hp, stroke=0, fill=1)

    if label and label_at:
        c.setFillColor(black)
        c.setFont("Arial", 9)
        c.drawString(label_at[0], y(label_at[1]), label)


# Swimlane frame and headings
c.setStrokeColor(black)
c.setLineWidth(1.2)
for x in (18, 282, 642, 882):
    c.line(x, y(18), x, y(1680))

draw_text_center(150, 38, ["Nhân viên"], size=14, bold=True)
draw_text_center(462, 38, ["Hệ thống"], size=14, bold=True)
draw_text_center(762, 38, ["Thiết bị và kho dữ liệu"], size=14, bold=True)

# Start and early activities
c.setFillColor(black)
c.circle(150, y(72), 9, stroke=1, fill=1)
arrow([(150, 81), (150, 104)])
rounded_node(150, 105, 160, 48, ["Đăng nhập hệ thống"])
arrow([(150, 153), (150, 176)])
rounded_node(150, 177, 176, 52, ["Mở chức năng", "tạo phiếu nhập"])
arrow([(238, 203), (374, 203)])
rounded_node(462, 177, 176, 52, ["Hiển thị biểu mẫu", "phiếu nhập kho"])
arrow([(462, 229), (462, 252), (150, 252), (150, 270)])
rounded_node(150, 271, 184, 56, ["Chọn nhà cung cấp", "và kho nhập"])
arrow([(150, 327), (150, 350)])
rounded_node(150, 351, 184, 54, ["Quét mã vạch", "sản phẩm"])
arrow([(242, 378), (374, 378)])
rounded_node(462, 351, 176, 54, ["Tiếp nhận và tra cứu", "mã vạch"])
arrow([(462, 405), (462, 436)])
diamond(462, 437, 132, 82, ["Tìm thấy", "sản phẩm?"])

# Not found branch
arrow([(396, 478), (338, 478), (338, 556), (374, 556)], "Không", (344, 466))
rounded_node(462, 530, 176, 54, ["Thông báo mã không hợp lệ", "hoặc không tìm thấy"])
arrow([(550, 557), (676, 557)])
rounded_node(762, 530, 172, 54, ["ESP32-S3 bật", "LED màu đỏ"])
arrow([(762, 584), (762, 618), (267, 618), (267, 378), (242, 378)])

# Found branch
arrow([(462, 519), (462, 651), (676, 651)], "Có", (556, 605))
rounded_node(762, 625, 172, 52, ["ESP32-S3 bật", "LED màu xanh"])
arrow([(676, 651), (550, 651)])
rounded_node(462, 625, 176, 52, ["Hiển thị thông tin", "sản phẩm"])
arrow([(374, 651), (267, 651), (267, 711), (242, 711)])
rounded_node(150, 685, 184, 54, ["Chọn hoặc tạo", "lô sản phẩm"])
arrow([(150, 739), (150, 763)])
rounded_node(150, 764, 198, 70, ["Nhập số lượng, giá nhập", "ngày sản xuất", "và hạn dùng"])
arrow([(150, 834), (150, 858)])
rounded_node(150, 859, 184, 54, ["Thêm sản phẩm", "vào phiếu nhập"])
arrow([(150, 913), (150, 940)])
diamond(150, 941, 126, 82, ["Còn sản phẩm", "cần nhập?"])

# More product loop
arrow([(87, 982), (35, 982), (35, 378), (58, 378)], "Có", (42, 970))

# Review and validation
arrow([(150, 1023), (150, 1050), (374, 1050)], "Không", (163, 1040))
rounded_node(462, 1024, 176, 52, ["Hiển thị toàn bộ", "phiếu nhập"])
arrow([(374, 1050), (267, 1050), (267, 1110), (242, 1110)])
rounded_node(150, 1084, 184, 54, ["Kiểm tra và xác nhận", "phiếu nhập"])
arrow([(242, 1111), (374, 1111)])
rounded_node(462, 1084, 176, 54, ["Kiểm tra dữ liệu", "và quyền thực hiện"])
arrow([(462, 1138), (462, 1166)])
diamond(462, 1167, 126, 82, ["Dữ liệu", "hợp lệ?"])

# Invalid validation branch
arrow([(399, 1208), (344, 1208), (344, 1280), (374, 1280)], "Không", (350, 1197))
rounded_node(462, 1254, 176, 54, ["Thông báo lỗi và giữ", "phiếu ở trạng thái nháp"])
arrow([(374, 1281), (292, 1281), (292, 799), (249, 799)])

# Successful transaction branch
arrow([(462, 1249), (462, 1325)], "Có", (556, 1282))
rounded_node(462, 1325, 176, 54, ["Hoàn tất phiếu nhập", "trong một giao dịch"])
arrow([(550, 1352), (676, 1352)])
rounded_node(762, 1325, 172, 54, ["Tăng tồn kho", "theo kho và lô"])
arrow([(762, 1379), (762, 1403)])
rounded_node(762, 1404, 172, 54, ["Ghi lịch sử", "biến động tồn kho"])
arrow([(676, 1431), (550, 1431)])
rounded_node(462, 1404, 176, 54, ["Cập nhật phiếu nhập", "sang Hoàn thành"])
arrow([(462, 1458), (462, 1482)])
rounded_node(462, 1483, 176, 50, ["Lưu giao dịch thành công"])
arrow([(462, 1533), (462, 1564)])

# End node
c.setStrokeColor(black)
c.setFillColor(black)
c.circle(462, y(1578), 12, stroke=1, fill=1)
c.setFillColor(white)
c.circle(462, y(1578), 6, stroke=0, fill=1)

c.showPage()
c.save()
print(PDF)
