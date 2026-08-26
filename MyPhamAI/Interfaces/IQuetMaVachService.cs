using MyPhamAI.ViewModels;
namespace MyPhamAI.Interfaces;
public interface IQuetMaVachService{Task<KetQuaQuetMaVachViewModel?> TimSanPhamAsync(string maVach);}
