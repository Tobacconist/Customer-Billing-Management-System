using System.Data.Entity;

namespace TalimatApp
{
    public class TalimatDal
    {
        public List<Abone> GetAll()
        {
            using (var context = new TalimatContext())
            {
                return context.Abones.ToList();
            }
        }

        public Abone? GetById(int aboneNo)
        {
            using (var context = new TalimatContext())
            {
                return context.Abones.FirstOrDefault(a => a.AboneNo == aboneNo);
            }
        }

        public void Add(Abone abone)
        {
            using (var context = new TalimatContext())
            {
                context.Abones.Add(abone);
                context.SaveChanges();
            }
        }

        public void Update(Abone abone)
        {
            using (var context = new TalimatContext())
            {
                context.Entry(abone).State = EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void Delete(int aboneNo)
        {
            using (var context = new TalimatContext())
            {
                context.Entry(new Abone { AboneNo = aboneNo }).State = EntityState.Deleted;
                context.SaveChanges();
            }
        }
    }
}
