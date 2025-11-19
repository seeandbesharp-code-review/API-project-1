using Model;

namespace Services
{
    public interface IPasswordService
    {
        PassWord GetStrengthByPassword(PassWord p);
    }
}