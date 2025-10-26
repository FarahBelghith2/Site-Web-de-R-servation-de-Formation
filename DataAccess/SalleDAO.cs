using csWorkshop4.Models;
using Microsoft.EntityFrameworkCore;

namespace csWorkshop4.DataAccess
{
    public class SalleDAO
    {
        private readonly ApplicationContext context;

        public SalleDAO(ApplicationContext context)
        {
            this.context = context;
        }

        public List<Salle> GetAll()
        {
            return context.Salles.ToList();
        }

        public Salle? GetById(int id)
        {
            return context.Salles.Find(id);
        }

        public void Add(Salle salle)
        {
            context.Salles.Add(salle);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            var salle = context.Salles.Find(id);
            if (salle != null)
            {
                context.Salles.Remove(salle);
                context.SaveChanges();
            }
        }

        public void Update(Salle salle)
        {
            context.Salles.Update(salle);
            context.SaveChanges();
        }
    }
}
