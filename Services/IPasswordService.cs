using Model;

namespace Services
{
    public interface IPasswordService
    {
        PassWord getStrengthByPassword(PassWord p);
    }
}