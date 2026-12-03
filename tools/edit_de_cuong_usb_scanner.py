from copy import deepcopy
from pathlib import Path

from docx import Document


SOURCE = Path(r"C:\Users\admin\Downloads\Đề cương đồ án tốt nghiệp-Bùi Hải Đường(1).docx")
OUTPUT = Path(r"C:\Users\admin\source\repos\MyPhamAI\Đề cương đồ án-Bùi Hải Đường-hoàn chỉnh-dự báo.docx")


REPLACEMENTS = {
    72: (
        "Ngoài ra, hệ thống ứng dụng IoT trong quản lý nhập và xuất sản phẩm thông qua "
        "máy quét mã vạch USB và thiết bị ESP32-S3. Máy quét USB được kết nối với máy tính "
        "hoặc điện thoại, hoạt động như thiết bị bàn phím HID và nhập mã vạch trực tiếp vào website. "
        "Hệ thống ASP.NET Core tiếp nhận mã, nhận diện sản phẩm và hỗ trợ thực hiện nghiệp vụ "
        "nhập kho, xuất kho. Sau khi xử lý, kết quả được truyền qua API HTTPS đến ESP32-S3 để báo hiệu "
        "trực quan bằng đèn LED RGB. Qua đó, website góp phần nâng cao hiệu quả quản lý sản phẩm, "
        "đơn hàng và kho hàng của doanh nghiệp."
    ),
    76: (
        "Đối với thành phần IoT, đề tài sử dụng ESP32-S3 làm thiết bị báo hiệu trạng thái. "
        "Máy quét mã vạch USB được kết nối với máy tính hoặc điện thoại để nhập mã vạch "
        "trực tiếp vào website. Website đồng thời tích hợp thư viện ZXing Browser để quét mã bằng camera "
        "điện thoại. Sau khi hệ thống xử lý nghiệp vụ nhập hoặc xuất kho, ESP32-S3 kết nối Wi-Fi, "
        "nhận kết quả từ API HTTPS và báo hiệu bằng đèn LED RGB."
    ),
    84: (
        "Đối với nghiệp vụ quản lý kho và IoT, đề tài nghiên cứu quy trình nhập kho, xuất kho "
        "và kiểm kê sản phẩm, đồng thời tìm hiểu phương pháp sử dụng mã vạch để nhận diện sản phẩm. "
        "Mã vạch được thu nhận bằng camera điện thoại hoặc máy quét USB kết nối với máy tính, "
        "điện thoại và được gửi đến website để xác định sản phẩm, đối chiếu thông tin và hỗ trợ cập nhật "
        "tồn kho sau khi giao dịch được xác nhận. ESP32-S3 nhận trạng thái xử lý từ API qua Wi-Fi để báo hiệu cho nhân viên."
    ),
    89: (
        "Đối với chức năng quản lý nhập/xuất kho bằng mã vạch, quá trình thực nghiệm được thực hiện "
        "theo hai phương thức thu nhận mã. Thứ nhất, website tích hợp thư viện ZXing Browser để truy cập camera "
        "trên điện thoại và nhận diện mã vạch trực tiếp trên trình duyệt. Thứ hai, máy quét mã vạch USB "
        "được kết nối với máy tính hoặc điện thoại và nhập dữ liệu trực tiếp vào website theo cơ chế bàn phím HID. "
        "Hệ thống ASP.NET Core xác định sản phẩm và xử lý nghiệp vụ. Khi nhập kho, hệ thống ghi nhận thông tin lô "
        "và số lượng nhập; khi xuất kho, hệ thống đối chiếu sản phẩm, số lượng cần xuất và tồn kho. "
        "Kết quả xử lý được truyền đến ESP32-S3 qua API HTTPS để báo hiệu bằng LED RGB."
    ),
    115: (
        "Bên cạnh đó, hệ thống còn hỗ trợ quản lý nhập kho, xuất kho và kiểm kê sản phẩm "
        "thông qua mã vạch. Nhân viên có thể sử dụng camera điện thoại hoặc máy quét mã vạch USB "
        "kết nối với máy tính, điện thoại để ghi nhận sản phẩm nhanh chóng và cập nhật dữ liệu "
        "tồn kho chính xác hơn. Ngoài các chức năng dành cho khách hàng, website còn hỗ trợ nhân viên "
        "và quản trị viên trong việc quản lý sản phẩm, danh mục, thương hiệu, khách hàng, đơn hàng, "
        "nhà cung cấp, kho hàng, khuyến mãi và thống kê hoạt động kinh doanh."
    ),
    150: (
        "Đối với chức năng dự báo tồn kho, đề tài sử dụng phương pháp trung bình trượt có trọng số "
        "trên dữ liệu xuất kho trong 90 ngày, kết hợp hệ số xu hướng và mức tồn kho an toàn để ước lượng "
        "nhu cầu sản phẩm. Kết quả giúp quản trị viên nhận biết sản phẩm có nguy cơ thiếu hàng, theo dõi xu hướng "
        "nhu cầu và tham khảo số lượng cần nhập. DeepSeek API được sử dụng để hỗ trợ phân tích và diễn giải "
        "kết quả thành khuyến nghị cho quản trị viên."
    ),
    151: (
        "Đối với công nghệ hỗ trợ quản lý nhập và xuất sản phẩm, mã vạch được sử dụng để định danh "
        "và nhận diện sản phẩm. Website tích hợp thư viện ZXing Browser để quét mã bằng camera điện thoại; "
        "ngoài ra, máy quét mã vạch USB có thể kết nối với máy tính hoặc điện thoại để nhập mã trực tiếp "
        "vào website. Sau khi quét, mã vạch được gửi đến hệ thống ASP.NET Core để tìm kiếm, đối chiếu "
        "và xử lý dữ liệu. ESP32-S3 không trực tiếp nhận dữ liệu từ máy quét mà kết nối Wi-Fi, nhận kết quả "
        "từ API và báo hiệu trạng thái nhập/xuất kho bằng LED RGB."
    ),
    259: (
        "Đối với thành phần IoT, hệ thống sử dụng ESP32-S3 làm thiết bị báo hiệu trạng thái. "
        "ESP32-S3 được lập trình bằng C/C++ trên Arduino IDE, kết nối mạng Wi-Fi và gửi yêu cầu định kỳ "
        "đến Web API của hệ thống ASP.NET Core. Mã vạch được thu nhận bằng camera điện thoại thông qua "
        "ZXing Browser hoặc bằng máy quét USB kết nối với máy tính, điện thoại. Website tiếp nhận mã, "
        "xác định sản phẩm và xử lý nghiệp vụ nhập kho hoặc xuất kho. Kết quả được cung cấp qua API HTTPS "
        "để ESP32-S3 nhận và báo hiệu bằng LED RGB."
    ),
    267: (
        "Đối với nhân viên, hệ thống triển khai các chức năng xử lý đơn hàng, lập phiếu nhập kho, "
        "phiếu xuất kho, kiểm kê và quản lý số lượng tồn. Trong quá trình nhập và xuất sản phẩm, nhân viên "
        "có thể sử dụng camera điện thoại qua ZXing Browser hoặc máy quét mã vạch USB kết nối với máy tính, "
        "điện thoại để nhập mã trực tiếp vào website. Hệ thống xác định sản phẩm, đối chiếu thông tin, "
        "ghi nhận số lượng và chỉ cập nhật tồn kho sau khi nhân viên xác nhận giao dịch. Sau đó, kết quả xử lý "
        "được truyền qua API đến ESP32-S3 để báo hiệu trực quan."
    ),
    295: (
        "Chức năng nhập và xuất sản phẩm bằng mã vạch vẫn cần nhân viên thực hiện thao tác quét "
        "từng loại sản phẩm và xác nhận giao dịch. Khả năng đọc mã vạch có thể chịu ảnh hưởng bởi chất lượng mã, "
        "ánh sáng, camera hoặc máy quét USB kết nối với máy tính, điện thoại."
    ),
}


MLNET_REPLACEMENTS = {
    71: (
        "Đề tài hướng đến việc số hóa quy trình kinh doanh mỹ phẩm, giúp khách hàng dễ dàng tìm kiếm sản phẩm, "
        "xem thông tin chi tiết, thêm sản phẩm vào giỏ hàng, đặt hàng, thanh toán và theo dõi đơn hàng trực tuyến. "
        "Bên cạnh đó, hệ thống tích hợp AI Chatbot tư vấn mỹ phẩm, AI Search hỗ trợ tìm kiếm bằng ngôn ngữ tự nhiên "
        "và AI hỗ trợ phân tích kết quả dự báo tồn kho. AI Chatbot và AI Search được tích hợp thông qua DeepSeek API. "
        "Chức năng dự báo tồn kho sử dụng trung bình trượt có trọng số trên dữ liệu xuất kho 90 ngày, kết hợp "
        "hệ số xu hướng và tồn kho an toàn; DeepSeek API hỗ trợ phân tích và diễn giải kết quả."
    ),
    75: (
        "Phạm vi nghiên cứu của đề tài tập trung vào việc xây dựng website bằng C# trên nền tảng ASP.NET Core 8 MVC, "
        "sử dụng Entity Framework Core để thao tác dữ liệu, SQL Server để lưu trữ và quản lý dữ liệu, phát triển trên "
        "Visual Studio 2022. AI Chatbot và AI Search được tích hợp thông qua DeepSeek API nhằm xử lý ngôn ngữ tự nhiên "
        "và khai thác dữ liệu sản phẩm. Chức năng dự báo tồn kho sử dụng trung bình trượt có trọng số, hệ số xu hướng "
        "và tồn kho an toàn; DeepSeek API hỗ trợ phân tích kết quả thành khuyến nghị cho quản trị viên."
    ),
    83: (
        "Đối với trí tuệ nhân tạo, đề tài nghiên cứu phương pháp tích hợp AI vào website, phương thức giao tiếp với "
        "DeepSeek API và cách khai thác dữ liệu sản phẩm để phục vụ AI Chatbot, AI Search. Đối với dự báo tồn kho, "
        "đề tài nghiên cứu phương pháp trung bình trượt có trọng số kết hợp hệ số xu hướng và tồn kho an toàn để ước lượng "
        "nhu cầu, cảnh báo nguy cơ thiếu hàng và hỗ trợ lập kế hoạch nhập hàng."
    ),
    90: (
        "Các chức năng trí tuệ nhân tạo được tích hợp và thử nghiệm trên dữ liệu của hệ thống. AI Chatbot và AI Search "
        "được tích hợp thông qua DeepSeek API và kiểm thử bằng các tình huống liên quan đến sản phẩm, thành phần, công dụng, "
        "loại da, mức giá và các câu tìm kiếm bằng ngôn ngữ tự nhiên. Chức năng dự báo tồn kho được xây dựng "
        "và thử nghiệm bằng trung bình trượt có trọng số trên dữ liệu xuất kho 90 ngày, kết hợp hệ số xu hướng "
        "và tồn kho an toàn. DeepSeek API hỗ trợ phân tích kết quả nhằm cảnh báo nguy cơ thiếu hàng và đề xuất số lượng nhập tham khảo."
    ),
    209: (
        "Quá trình triển khai bao gồm cấu hình môi trường chạy ứng dụng, kết nối cơ sở dữ liệu, thiết lập các biến môi trường "
        "và cấu hình DeepSeek API phục vụ AI Chatbot, AI Search và phân tích kết quả dự báo tồn kho. Các thông tin nhạy cảm "
        "như chuỗi kết nối cơ sở dữ liệu và DeepSeek API Key được lưu trong cấu hình của Azure App Service thay vì lưu trực tiếp "
        "trong mã nguồn. Chức năng dự báo tồn kho được tích hợp trực tiếp vào hệ thống bằng trung bình trượt có trọng số, "
        "hệ số xu hướng và tồn kho an toàn."
    ),
    261: (
        "Chức năng dự báo tồn kho sử dụng dữ liệu xuất kho trong 90 ngày làm dữ liệu đầu vào. Hệ thống áp dụng "
        "phương pháp trung bình trượt có trọng số, trong đó dữ liệu gần nhất được gán trọng số cao hơn, sau đó kết hợp "
        "hệ số xu hướng và tồn kho an toàn để ước lượng nhu cầu, cảnh báo nguy cơ thiếu hàng và đề xuất số lượng cần nhập. "
        "DeepSeek API hỗ trợ phân tích và diễn giải kết quả để quản trị viên tham khảo trong quá trình ra quyết định."
    ),
    341: (
        "[12] Hyndman, R. J., & Athanasopoulos, G. (2021). Forecasting: Principles and Practice "
        "(3rd ed.). OTexts. Nội dung về phương pháp trung bình trượt và dự báo chuỗi thời gian. Truy cập tại:"
    ),
    342: "https://otexts.com/fpp3/moving-averages.html",
    343: "",
    344: (
        "[13] NIST/SEMATECH. (n.d.). Introduction to Time Series Analysis. Engineering Statistics Handbook. "
        "Tài liệu giới thiệu phân tích chuỗi thời gian và các kỹ thuật trung bình trượt. Truy cập tại:"
    ),
    345: "https://www.itl.nist.gov/div898/handbook/pmc/section4/pmc4.htm",
    346: "",
}


ESP_STATUS_REPLACEMENTS = {
    72: (
        "Ngoài ra, hệ thống ứng dụng IoT trong quản lý nhập và xuất sản phẩm thông qua máy quét mã vạch USB "
        "và thiết bị ESP32-S3. Máy quét USB được kết nối với máy tính hoặc điện thoại, hoạt động như bàn phím HID "
        "và nhập mã vạch trực tiếp vào website. Hệ thống ASP.NET Core tiếp nhận mã, nhận diện và đối chiếu sản phẩm. "
        "Kết quả tra cứu được truyền qua API HTTPS đến ESP32-S3; LED RGB sáng xanh khi tìm thấy sản phẩm phù hợp "
        "và sáng đỏ khi không tìm thấy hoặc mã không hợp lệ. Việc cập nhật tồn kho chỉ được thực hiện sau khi nhân viên "
        "xác nhận phiếu nhập hoặc phiếu xuất."
    ),
    76: (
        "Đối với thành phần IoT, đề tài sử dụng ESP32-S3 làm thiết bị báo hiệu kết quả nhận diện mã vạch. "
        "Máy quét mã vạch USB được kết nối với máy tính hoặc điện thoại để nhập mã trực tiếp vào website. "
        "Website đồng thời tích hợp ZXing Browser để quét mã bằng camera điện thoại. ESP32-S3 kết nối Wi-Fi, nhận kết quả "
        "tra cứu từ API HTTPS và điều khiển LED RGB: màu xanh khi tìm thấy sản phẩm, màu đỏ khi không tìm thấy "
        "hoặc mã không hợp lệ."
    ),
    84: (
        "Đối với nghiệp vụ quản lý kho và IoT, đề tài nghiên cứu quy trình nhập kho, xuất kho và kiểm kê sản phẩm, "
        "đồng thời tìm hiểu phương pháp sử dụng mã vạch để nhận diện sản phẩm. Mã vạch được thu nhận bằng camera điện thoại "
        "hoặc máy quét USB kết nối với máy tính, điện thoại và được gửi đến website để xác định, đối chiếu sản phẩm. "
        "ESP32-S3 nhận kết quả tra cứu từ API qua Wi-Fi và báo hiệu xanh hoặc đỏ cho nhân viên. Số lượng tồn chỉ thay đổi "
        "khi phiếu nhập hoặc phiếu xuất được xác nhận thành công."
    ),
    89: (
        "Đối với chức năng quản lý nhập/xuất kho bằng mã vạch, quá trình thực nghiệm được thực hiện theo hai phương thức "
        "thu nhận mã. Thứ nhất, website tích hợp ZXing Browser để truy cập camera trên điện thoại. Thứ hai, máy quét mã vạch USB "
        "được kết nối với máy tính hoặc điện thoại và nhập dữ liệu vào website theo cơ chế bàn phím HID. Hệ thống tra cứu "
        "và đối chiếu sản phẩm, sau đó gửi kết quả đến ESP32-S3 qua API HTTPS. LED RGB sáng xanh khi tìm thấy sản phẩm phù hợp "
        "và sáng đỏ khi không tìm thấy hoặc mã không hợp lệ. Sau khi nhận diện thành công, nhân viên tiếp tục nhập thông tin, "
        "đối chiếu số lượng và xác nhận phiếu để cập nhật tồn kho."
    ),
    151: (
        "Đối với công nghệ hỗ trợ quản lý nhập và xuất sản phẩm, mã vạch được sử dụng để định danh và nhận diện sản phẩm. "
        "Website tích hợp ZXing Browser để quét mã bằng camera điện thoại; ngoài ra, máy quét mã vạch USB có thể kết nối "
        "với máy tính hoặc điện thoại để nhập mã trực tiếp vào website. Sau khi quét, hệ thống ASP.NET Core tra cứu và đối chiếu sản phẩm. "
        "ESP32-S3 không trực tiếp nhận dữ liệu từ máy quét mà kết nối Wi-Fi, nhận kết quả tra cứu từ API và báo hiệu "
        "bằng LED RGB: xanh khi tìm thấy sản phẩm, đỏ khi không tìm thấy hoặc mã không hợp lệ."
    ),
    259: (
        "Đối với thành phần IoT, hệ thống sử dụng ESP32-S3 làm thiết bị báo hiệu kết quả nhận diện mã vạch. "
        "ESP32-S3 được lập trình bằng C/C++ trên Arduino IDE, kết nối Wi-Fi và gửi yêu cầu định kỳ đến Web API của hệ thống ASP.NET Core. "
        "Mã vạch được thu nhận bằng camera điện thoại qua ZXing Browser hoặc máy quét USB kết nối với máy tính, điện thoại. "
        "Website tiếp nhận mã, tra cứu sản phẩm và cung cấp trạng thái qua API HTTPS. ESP32-S3 nhận trạng thái TimThay hoặc KhongTimThay "
        "và điều khiển LED RGB tương ứng màu xanh hoặc màu đỏ."
    ),
    267: (
        "Đối với nhân viên, hệ thống triển khai các chức năng xử lý đơn hàng, lập phiếu nhập kho, phiếu xuất kho, kiểm kê "
        "và quản lý số lượng tồn. Nhân viên có thể sử dụng camera điện thoại qua ZXing Browser hoặc máy quét mã vạch USB kết nối "
        "với máy tính, điện thoại để nhập mã vào website. Ngay sau khi tra cứu, hệ thống gửi trạng thái nhận diện đến ESP32-S3 "
        "để báo LED xanh hoặc đỏ. Sau đó, nhân viên ghi nhận số lượng, đối chiếu thông tin và xác nhận giao dịch; "
        "tồn kho chỉ được cập nhật khi phiếu nhập hoặc phiếu xuất được xác nhận thành công."
    ),
}


SCHEDULE_PARAGRAPH_REPLACEMENTS = {
    93: "Từ 24/08/2026 đến 04/12/2026",
}


SCHEDULE_ROWS = [
    (
        "Tuần 1 (24/08 - 30/08/2026)",
        "Tìm hiểu yêu cầu đồ án, lựa chọn và xác định hướng thực hiện đề tài; tìm hiểu các công nghệ dự kiến sử dụng.",
    ),
    (
        "Tuần 2 (31/08 - 06/09/2026)",
        "Khảo sát website bán mỹ phẩm, quy trình mua hàng, quản lý đơn hàng, nhập kho, xuất kho và xác định yêu cầu hệ thống.",
    ),
    (
        "Tuần 3 (07/09 - 13/09/2026)",
        "Phân tích hệ thống, xác định các nhóm người dùng, quy trình nghiệp vụ và các chức năng chính.",
    ),
    (
        "Tuần 4 (14/09 - 20/09/2026)",
        "Thiết kế hệ thống, xây dựng sơ đồ Use Case, thiết kế cơ sở dữ liệu và giao diện tổng thể của website.",
    ),
    (
        "Tuần 5 (21/09 - 27/09/2026)",
        "Xây dựng cơ sở dữ liệu; cài đặt quản lý tài khoản, đăng ký, đăng nhập, phân quyền, danh mục và thương hiệu.",
    ),
    (
        "Tuần 6 (28/09 - 04/10/2026)",
        "Xây dựng chức năng quản lý sản phẩm, hình ảnh, giá bán, loại da, công dụng, tìm kiếm và lọc sản phẩm.",
    ),
    (
        "Tuần 7 (05/10 - 11/10/2026)",
        "Xây dựng giỏ hàng, đặt hàng, chi tiết đơn hàng, địa chỉ giao hàng, thanh toán và theo dõi trạng thái đơn hàng.",
    ),
    (
        "Tuần 8 (12/10 - 18/10/2026)",
        "Hoàn thiện quản lý đơn hàng, mã giảm giá, đánh giá sản phẩm, sản phẩm yêu thích và các chức năng phía khách hàng.",
    ),
    (
        "Tuần 9 (19/10 - 25/10/2026)",
        "Xây dựng phân hệ kho gồm nhà cung cấp, kho hàng, lô sản phẩm, tồn kho và lịch sử biến động số lượng.",
    ),
    (
        "Tuần 10 (26/10 - 01/11/2026)",
        "Xây dựng phiếu nhập, phiếu xuất; tích hợp quét mã vạch bằng camera và máy quét USB để nhận diện, đối chiếu sản phẩm.",
    ),
    (
        "Tuần 11 (02/11 - 08/11/2026)",
        "Hoàn thiện quy trình nhập/xuất, kiểm kê, dashboard; tích hợp ESP32-S3 nhận trạng thái tra cứu từ API và báo hiệu LED RGB.",
    ),
    (
        "Tuần 12 (09/11 - 15/11/2026)",
        "Xây dựng AI Search và AI Chatbot; chuẩn hóa dữ liệu sản phẩm, tích hợp DeepSeek API và kiểm thử các tình huống tìm kiếm, tư vấn.",
    ),
    (
        "Tuần 13 (16/11 - 22/11/2026)",
        "Xây dựng dự báo tồn kho bằng trung bình trượt có trọng số, hệ số xu hướng, tồn kho an toàn và DeepSeek hỗ trợ phân tích kết quả.",
    ),
    (
        "Tuần 14 (23/11 - 29/11/2026)",
        "Tích hợp và kiểm thử toàn bộ hệ thống; kiểm tra phân quyền, bảo mật, dữ liệu, quy trình nhập/xuất, các chức năng AI và IoT.",
    ),
    (
        "Tuần 15 (30/11 - 04/12/2026)",
        "Khắc phục lỗi, hoàn thiện giao diện và chức năng; hoàn thiện báo cáo, chuẩn bị dữ liệu, thiết bị trình diễn và nội dung bảo vệ.",
    ),
]


FORECAST_PARAGRAPH_REPLACEMENTS = {
    66: (
        "Đề tài “Xây dựng website bán mỹ phẩm tích hợp trí tuệ nhân tạo và IoT trong quản lý nhập/xuất sản phẩm” "
        "có cơ sở khoa học dựa trên việc ứng dụng công nghệ thông tin, thương mại điện tử, cơ sở dữ liệu, lập trình web, "
        "trí tuệ nhân tạo và công nghệ IoT. Hệ thống số hóa các quy trình bán hàng, quản lý đơn hàng, khách hàng, nhập kho, "
        "xuất kho và tồn kho. AI được ứng dụng cho chatbot tư vấn, tìm kiếm sản phẩm bằng ngôn ngữ tự nhiên và hỗ trợ "
        "phân tích kết quả dự báo tồn kho."
    ),
    68: (
        "Về tính thực tiễn, nhu cầu mua sắm mỹ phẩm trực tuyến ngày càng phổ biến, trong khi sự đa dạng về thương hiệu, công dụng, "
        "thành phần, loại da và mức giá có thể gây khó khăn cho khách hàng khi lựa chọn. AI Chatbot và AI Search hỗ trợ tư vấn, "
        "tìm kiếm sản phẩm phù hợp. IoT hỗ trợ nhân viên nhận diện sản phẩm trong quy trình nhập/xuất kho. Bên cạnh đó, "
        "dữ liệu xuất kho trong 90 ngày và tồn kho hiện tại được sử dụng để dự báo nhu cầu; DeepSeek API hỗ trợ phân tích "
        "kết quả nhằm giúp quản trị viên chủ động hơn trong việc nhập hàng."
    ),
    77: (
        "Hệ thống phục vụ ba nhóm người dùng chính là khách hàng, nhân viên và quản trị viên. Khách hàng có thể xem sản phẩm, "
        "sử dụng AI Search, trao đổi với AI Chatbot, đặt hàng, thanh toán và theo dõi đơn hàng. Nhân viên có thể xử lý đơn hàng, "
        "lập phiếu nhập, phiếu xuất, kiểm kê và quét mã vạch. Quản trị viên quản lý dữ liệu hệ thống, theo dõi thống kê, "
        "kết quả dự báo tồn kho và phần phân tích hỗ trợ của AI để tham khảo khi lập kế hoạch nhập hàng."
    ),
    152: (
        "Dữ liệu xuất kho trong 90 ngày và tồn kho hiện tại được sử dụng làm đầu vào cho chức năng dự báo tồn kho. "
        "Kết quả tính toán được DeepSeek API hỗ trợ phân tích và diễn giải thành khuyến nghị, qua đó tạo sự liên kết giữa "
        "dữ liệu quản lý kho và công cụ hỗ trợ ra quyết định cho quản trị viên."
    ),
    180: (
        "Thông qua quá trình khảo sát, hệ thống xác định ba nhóm người dùng chính gồm khách hàng, nhân viên và quản trị viên. "
        "Khách hàng cần có các chức năng xem sản phẩm, tìm kiếm, mua hàng, thanh toán, theo dõi đơn hàng, đánh giá, sử dụng AI Chatbot và AI Search. "
        "Nhân viên cần có các chức năng xử lý đơn hàng, lập phiếu nhập, phiếu xuất, kiểm kê và quét mã vạch bằng camera điện thoại "
        "hoặc máy quét USB. Quản trị viên cần có khả năng quản lý dữ liệu, theo dõi hoạt động kinh doanh, kết quả dự báo tồn kho "
        "và phần phân tích của AI để tham khảo khi lập kế hoạch nhập hàng."
    ),
    181: (
        "Bên cạnh các chức năng thương mại điện tử, quá trình khảo sát xác định yêu cầu cho các chức năng AI. "
        "AI Chatbot tư vấn dựa trên dữ liệu mỹ phẩm; AI Search phân tích yêu cầu tìm kiếm theo loại sản phẩm, loại da, công dụng, "
        "thương hiệu và khoảng giá. Chức năng dự báo tồn kho sử dụng dữ liệu xuất kho trong 90 ngày và tồn hiện tại; "
        "DeepSeek API hỗ trợ phân tích kết quả để cảnh báo nguy cơ thiếu hàng."
    ),
    186: (
        "Hệ thống được phân tích theo ba nhóm người dùng chính gồm khách hàng, nhân viên và quản trị viên. Khách hàng sử dụng "
        "các chức năng mua sắm, AI Chatbot và AI Search. Nhân viên xử lý đơn hàng, lập phiếu nhập, phiếu xuất, kiểm kê và quét mã vạch. "
        "Quản trị viên quản lý toàn bộ hệ thống, theo dõi kết quả dự báo tồn kho và phần phân tích hỗ trợ của AI."
    ),
    189: (
        "AI Chatbot khai thác thông tin sản phẩm trong cơ sở dữ liệu để hỗ trợ tư vấn về công dụng, thành phần, loại da và mức giá. "
        "AI Search phân tích yêu cầu bằng ngôn ngữ tự nhiên và truy vấn các sản phẩm phù hợp. Chức năng dự báo tồn kho sử dụng "
        "dữ liệu xuất kho trong 90 ngày và tồn hiện tại để ước lượng nhu cầu; DeepSeek API hỗ trợ phân tích kết quả "
        "và cảnh báo sản phẩm có nguy cơ thiếu hàng."
    ),
    193: (
        "Về thiết kế chức năng, hệ thống được chia thành ba phân hệ: khách hàng, nhân viên và quản trị viên. Phân hệ khách hàng "
        "hỗ trợ mua sắm, AI Chatbot và AI Search. Phân hệ nhân viên hỗ trợ xử lý đơn hàng, nhập kho, xuất kho, kiểm kê và quét mã vạch. "
        "Phân hệ quản trị viên hỗ trợ quản lý dữ liệu, thống kê, theo dõi kết quả dự báo tồn kho và phần phân tích của AI."
    ),
    194: (
        "Hệ thống tích hợp AI Chatbot tư vấn mỹ phẩm, AI Search và AI hỗ trợ phân tích kết quả dự báo tồn kho. AI Chatbot tiếp nhận "
        "câu hỏi và khai thác dữ liệu sản phẩm để tư vấn. AI Search phân tích câu tìm kiếm tự nhiên và truy vấn sản phẩm phù hợp. "
        "Phần dự báo được tính bằng trung bình trượt có trọng số, hệ số xu hướng và tồn kho an toàn; DeepSeek API phân tích "
        "kết quả để hỗ trợ quản trị viên."
    ),
    195: (
        "Về thiết kế quản lý nhập và xuất sản phẩm, mỗi loại sản phẩm được quản lý bằng mã sản phẩm và mã vạch. Nhân viên "
        "quét mã bằng camera trên thiết bị di động hoặc máy quét USB kết nối với máy tính, điện thoại. Hệ thống xác định sản phẩm, "
        "ghi nhận số lượng và chỉ cập nhật tồn kho khi phiếu được xác nhận. Lịch sử xuất kho được lưu lại để phục vụ thống kê "
        "và làm dữ liệu đầu vào cho chức năng dự báo tồn kho."
    ),
    203: (
        "Đối với phía quản trị viên, hệ thống triển khai các chức năng quản lý người dùng, sản phẩm, danh mục, thương hiệu, "
        "nhà cung cấp, đơn hàng, khuyến mãi, kho hàng, phiếu nhập và phiếu xuất. Chức năng dự báo tồn kho sử dụng dữ liệu xuất kho "
        "trong 90 ngày và tồn hiện tại để cảnh báo nguy cơ thiếu hàng, đề xuất số lượng nhập; DeepSeek API hỗ trợ phân tích "
        "và diễn giải kết quả."
    ),
    204: (
        "Trong quá trình triển khai, AI Chatbot và AI Search được kết nối với dữ liệu sản phẩm để nội dung tư vấn và kết quả "
        "tìm kiếm phù hợp với các sản phẩm đang kinh doanh. Chức năng dự báo tồn kho được thử nghiệm trên dữ liệu xuất kho "
        "trong 90 ngày và tồn hiện tại; kết quả tính toán được gửi đến DeepSeek API để hỗ trợ phân tích trước khi hiển thị trên giao diện quản trị."
    ),
    216: (
        "AI Chatbot được kiểm thử bằng các câu hỏi liên quan đến sản phẩm, thành phần, công dụng, loại da và mức giá; AI Search "
        "được kiểm thử bằng các câu tìm kiếm ngôn ngữ tự nhiên. Chức năng dự báo tồn kho được kiểm thử trên dữ liệu xuất kho "
        "trong 90 ngày và tồn hiện tại. Phần phân tích của DeepSeek được đánh giá về mức độ bám sát kết quả tính toán, cảnh báo "
        "thiếu hàng và đề xuất nhập hàng."
    ),
    255: (
        "Hệ thống triển khai quản lý nhập và xuất sản phẩm bằng mã vạch nhằm hỗ trợ nhân viên nhận diện sản phẩm, ghi nhận số lượng "
        "và cập nhật tồn kho. Lịch sử xuất kho trong 90 ngày và tồn hiện tại được sử dụng cho chức năng dự báo; DeepSeek API hỗ trợ "
        "phân tích và diễn giải kết quả."
    ),
    269: (
        "Chức năng dự báo tồn kho được triển khai phía quản trị, sử dụng dữ liệu xuất kho trong 90 ngày và tồn hiện tại "
        "để ước lượng nhu cầu, cảnh báo nguy cơ thiếu hàng và đề xuất số lượng nhập. DeepSeek API nhận kết quả tính toán và hỗ trợ "
        "phân tích thành khuyến nghị để quản trị viên tham khảo khi ra quyết định."
    ),
    273: (
        "Quản trị viên có thể quản lý dữ liệu chính của hệ thống, theo dõi tình hình kinh doanh, số lượng tồn kho, "
        "kết quả dự báo và phần phân tích hỗ trợ của AI để nhận biết sản phẩm có nguy cơ thiếu hàng, tham khảo kế hoạch nhập hàng phù hợp."
    ),
    289: (
        "Bên cạnh các chức năng thương mại điện tử, hệ thống tích hợp AI Chatbot, AI Search và AI hỗ trợ phân tích kết quả "
        "dự báo tồn kho. AI Chatbot hỗ trợ khách hàng tìm hiểu, lựa chọn mỹ phẩm; AI Search cho phép tìm kiếm bằng ngôn ngữ tự nhiên; "
        "phần phân tích kết quả dự báo giúp quản trị viên nhận biết nguy cơ thiếu hàng và tham khảo kế hoạch nhập hàng."
    ),
    293: (
        "Bên cạnh những kết quả dự kiến đạt được, hệ thống vẫn còn một số hạn chế. AI Chatbot và AI Search phụ thuộc vào chất lượng "
        "dữ liệu sản phẩm. Chức năng dự báo phụ thuộc vào số lượng, tính liên tục của dữ liệu xuất kho trong 90 ngày và không "
        "phải là mô hình học máy. Khi dữ liệu thực tế còn ít, kết quả chỉ nên được sử dụng để tham khảo; phần phân tích của DeepSeek "
        "cũng cần được đối chiếu với kết quả tính toán."
    ),
}


PHRASE_REPLACEMENTS = {
    "thiết bị quét mã vạch để ghi nhận sản phẩm": (
        "camera điện thoại hoặc máy quét mã vạch USB kết nối với máy tính, "
        "điện thoại để ghi nhận sản phẩm"
    ),
    "camera trên điện thoại trong quá trình phát triển và kiểm thử hoặc sử dụng thiết bị quét mã vạch chuyên dụng khi triển khai thực tế": (
        "camera trên điện thoại hoặc máy quét mã vạch USB kết nối với máy tính, "
        "điện thoại"
    ),
    "thiết bị quét mã vạch để nhận diện sản phẩm": (
        "camera điện thoại hoặc máy quét mã vạch USB kết nối với máy tính, "
        "điện thoại để nhận diện sản phẩm"
    ),
    "thiết bị quét chuyên dụng có kết nối với hệ thống": (
        "máy quét mã vạch USB kết nối với máy tính hoặc điện thoại"
    ),
    "camera trên điện thoại hoặc thiết bị quét mã vạch để đọc mã sản phẩm": (
        "camera trên điện thoại hoặc máy quét mã vạch USB kết nối với máy tính, "
        "điện thoại để đọc mã sản phẩm"
    ),
    "camera trên điện thoại hoặc thiết bị quét mã vạch để đọc mã sản phẩm": (
        "camera trên điện thoại hoặc máy quét mã vạch USB kết nối với máy tính, "
        "điện thoại để đọc mã sản phẩm"
    ),
    "camera trên điện thoại hoặc thiết bị quét mã vạch": (
        "camera trên điện thoại hoặc máy quét mã vạch USB kết nối với máy tính, điện thoại"
    ),
    "camera điện thoại và thiết bị quét chuyên dụng": (
        "camera điện thoại và máy quét mã vạch USB kết nối với máy tính, điện thoại"
    ),
}


FORECAST_PHRASE_REPLACEMENTS = {
    "dữ liệu lịch sử bán hàng, nhập kho, xuất kho và tồn kho hiện tại": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu lịch sử bán hàng, nhập kho, xuất kho và tồn kho": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu bán hàng, nhập kho, xuất kho và số lượng tồn hiện tại": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu bán hàng, nhập kho và xuất kho": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu bán hàng và lịch sử nhập xuất": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu bán hàng và lịch sử nhập/xuất kho": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu bán hàng và nhập xuất": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu lịch sử phát sinh trong quá trình bán hàng và quản lý kho": (
        "dữ liệu xuất kho trong 90 ngày và số lượng tồn hiện tại"
    ),
    "dữ liệu về bán hàng và tồn kho": (
        "dữ liệu xuất kho trong 90 ngày và tồn kho hiện tại"
    ),
    "dữ liệu nhập, xuất và bán hàng": (
        "dữ liệu xuất kho trong 90 ngày và tồn kho hiện tại"
    ),
    "AI dự báo tồn kho": "AI hỗ trợ phân tích kết quả dự báo tồn kho",
}


def replace_paragraph_text(paragraph, text):
    first_rpr = None
    for run in paragraph.runs:
        if run._r.rPr is not None:
            first_rpr = deepcopy(run._r.rPr)
            break

    for run in list(paragraph.runs):
        paragraph._p.remove(run._r)

    new_run = paragraph.add_run(text)
    if first_rpr is not None:
        if new_run._r.rPr is not None:
            new_run._r.remove(new_run._r.rPr)
        new_run._r.insert(0, first_rpr)


def main():
    document = Document(SOURCE)
    changed = []

    all_replacements = {
        **REPLACEMENTS,
        **MLNET_REPLACEMENTS,
        **ESP_STATUS_REPLACEMENTS,
        **SCHEDULE_PARAGRAPH_REPLACEMENTS,
        **FORECAST_PARAGRAPH_REPLACEMENTS,
    }
    for index, text in all_replacements.items():
        replace_paragraph_text(document.paragraphs[index], text)
        changed.append(index)

    for index, paragraph in enumerate(document.paragraphs):
        if index in all_replacements:
            continue
        updated = paragraph.text
        for old, new in PHRASE_REPLACEMENTS.items():
            updated = updated.replace(old, new)
        for old, new in FORECAST_PHRASE_REPLACEMENTS.items():
            updated = updated.replace(old, new)
        if updated != paragraph.text:
            replace_paragraph_text(paragraph, updated)
            changed.append(index)

    schedule_table = document.tables[0]
    location = "Trường ĐH Tài Nguyên Và Môi Trường TP Hồ Chí Minh"
    for row_index, (time_text, task_text) in enumerate(SCHEDULE_ROWS, start=1):
        row = schedule_table.rows[row_index]
        for cell, value in zip(row.cells, (time_text, task_text, location)):
            replace_paragraph_text(cell.paragraphs[0], value)
            for extra_paragraph in list(cell.paragraphs[1:]):
                cell._tc.remove(extra_paragraph._p)

    expected_row_count = len(SCHEDULE_ROWS) + 1
    while len(schedule_table.rows) > expected_row_count:
        schedule_table._tbl.remove(schedule_table.rows[-1]._tr)

    document.save(OUTPUT)
    print(f"Saved: {OUTPUT}")
    print("Changed paragraphs:", ", ".join(map(str, sorted(changed))))


if __name__ == "__main__":
    main()
