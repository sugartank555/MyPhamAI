using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MyPhamAI.Helpers;

public static class DuongDanHelper
{
    public static string Tao(string giaTri)
    {
        var khongDau = giaTri.Trim().ToLowerInvariant().Replace("đ", "d");
        var chuanHoa = khongDau.Normalize(NormalizationForm.FormD);
        var khongDauThanh = new string(chuanHoa
            .Where(kyTu => CharUnicodeInfo.GetUnicodeCategory(kyTu) != UnicodeCategory.NonSpacingMark)
            .ToArray())
            .Normalize(NormalizationForm.FormC);

        return Regex.Replace(khongDauThanh, "[^a-z0-9]+", "-").Trim('-');
    }
}
