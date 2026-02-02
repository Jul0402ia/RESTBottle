namespace RESTBottle.Models
{
    public class BottlesRepository
    {
        private List<Bottle> bottles = new List<Bottle>();
        private int nextId = 1;

        public BottlesRepository() 
        {
            Add( new Bottle() { Volume = 500, Description = "Water Bottle" } );
            Add( new Bottle() { Volume = 330, Description = "Juice Bottle" } );
            Add( new Bottle() { Volume = 750, Description = "Soda Bottle" } );
        }
        public IEnumerable<Bottle> GetAll()
        {
            return bottles;
        }
        public Bottle Add(Bottle bottle)
        {
            bottle.Id = nextId++;
            bottles.Add(bottle);
            return bottle;
        }
        public Bottle? GetById(int id)
        {
            return bottles.FirstOrDefault(b => b.Id == id);
        }
        public Bottle? Remove(int id)
        {
            Bottle?bottle = GetById(id); 
            if (bottle !=null)
                {
                bottles.Remove(bottle);
                return bottle;
            }
            return null;
        }
        public Bottle? Update(int id, Bottle updatedBottleData)
        {
            Bottle? existingBottleData = GetById(id);
            if (existingBottleData != null)
            {
                existingBottleData.Volume = updatedBottleData.Volume;
                existingBottleData.Description = updatedBottleData.Description;
                return existingBottleData;
            }
            return null;
        }
    }
}
