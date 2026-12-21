using MVC_Demo03.Models;

namespace MVC_Demo03.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private static readonly List<Plan> _plans = new List<Plan>
        {
            new Plan { Id = 1, Name = "Standard", Description = "Test", DurationDays = 90, Price = 1000, IsActive = true },
            new Plan { Id = 2, Name = "Premium", Description = "Test", DurationDays = 180, Price = 1800, IsActive = false },
            new Plan { Id = 3, Name = "Basic", Description = "Test", DurationDays = 30, Price = 500, IsActive = true }
        };

        public List<Plan> GetAll()
        {
            return _plans;
        }

        public Plan? GetById(int id)
        {
            return _plans.FirstOrDefault(p => p.Id == id);
        }

        public void Update(Plan plan)
        {
            var oldPlan = GetById(plan.Id);
            if (oldPlan == null || !oldPlan.IsActive)
            {
                return;
            }

            oldPlan.Description = plan.Description;
            oldPlan.DurationDays = plan.DurationDays;
            oldPlan.Price = plan.Price;
        }

        public void ToggleStatus(int id)
        {
            var plan = GetById(id);
            if (plan != null)
            {
                plan.IsActive = !plan.IsActive;
            }
        }
    }
}



