namespace ClinicApp.Data
{
    public class Specialty
    {
        public int SpecialtyId { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
