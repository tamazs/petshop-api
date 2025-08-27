namespace apidemo;

public class MyFakeDb
{
    public List<Pet> MyPets { get; set; } = new List<Pet>()
    {
        new Pet()
        {
            Id = 1,
            PetName = "Bob"
        }
    };
}