namespace RESTBottle.Models
{
    public class BottlesRepository
    {
        // Liste til at gemme flasker og opretter en nextId til at sætte Id på flaskerne
        private List<Bottle> bottles = new List<Bottle>();
        private int nextId = 1;

        public BottlesRepository() 
        {
            Add( new Bottle() { Volume = 500, Description = "Water Bottle" } );
            Add( new Bottle() { Volume = 330, Description = "Juice Bottle" } );
            Add( new Bottle() { Volume = 750, Description = "Soda Bottle" } );
        }
        // list implementerer IEnumerable. Bruges i forbindelse med databaser.
        // Giver mindre frihed ift. List<>.
        // Man starter med at oprette en liste og så kan man bruge IEnumerable til at returnere den.
        // Returnerer alle flasker i copyliste, så den originale liste ikke kan ændres udefra.

        //(filtrering + sortering)
        // Get kan kaldes med eller uden parameter.
        // Hvis den kaldes uden parameter, returneres alle flasker.
        // Hvis den kaldes med en parameter, returneres kun de flasker,
        // der har et volumen større end eller lig med det angivne volumen.
        public IEnumerable<Bottle> Get(int? valumeAtLeast = null, string? discriptionStartsWith = null, string? sortOrder = null)
        {
            IEnumerable<Bottle> result = new List<Bottle>(bottles);
            if (valumeAtLeast != null)
            {
                result = result.Where(b => b.Volume >= valumeAtLeast);
            }
            if (discriptionStartsWith != null)
            {
                result = result.Where(b => b.Description != null && b.Description.StartsWith(discriptionStartsWith));
            
            if (sortOrder != null)
            {
                switch(sortOrder)
                {
                  case "volume":
                  case "volumeAsc":
                      return bottles.OrderBy(b => b.Volume);
                  case "volumeDesc":
                      return bottles.OrderByDescending(b => b.Volume);
                  case "description":
                      return bottles.OrderBy(b => b.Description);
                }
            }
        }
            return result;

    }
        // Add bottle til listen og sætter Id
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
