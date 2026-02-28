using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace TalimatApp
{
   
    public class TalimatDal
    {
        public List<Abone> GetAll()
        {
            using (TalimatContext context = new TalimatContext())
            {
                return context.Abones.ToList(); 
            }
        }

        public void Add(Abone abone)
        {
            using (TalimatContext context = new TalimatContext())
            {
                context.Abones.Add(abone); 
                context.SaveChanges();
            }
        }

        public void Update(Abone abone)
        {
            using (TalimatContext context = new TalimatContext())
            {
                var entity = context.Entry(abone);
                entity.State = EntityState.Modified; 
                context.SaveChanges();
            }
        }

        public void Delete(Abone abone)
        {
            using (TalimatContext context = new TalimatContext())
            {
                var entity = context.Entry(abone);
                entity.State = EntityState.Deleted;
                context.SaveChanges();
            }
        }
        public Abone TalimatSorgula(int aboneNo)
        {
            using (TalimatContext context = new TalimatContext())
            {
                return context.Abones.FirstOrDefault(p => p.AboneNo == aboneNo); 
            }
        }
    }
}