using MVC_Demo03.Models;

namespace MVC_Demo03.Repositories
{
    public interface IPlanRepository
    {
        List<Plan> GetAll();
        Plan? GetById(int id);
        void Update(Plan plan);
        void ToggleStatus(int id);
    }
}



