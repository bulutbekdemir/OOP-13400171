using Homework.Libraries.Core;

namespace Homework.Libraries.Animal;

public abstract class Animal : Entity
{
    public string Name {get; init;}
    public bool RabiesVaccinated; 

    public Animal(string name)
    {
        this.Name = name;
    } 

    public virtual string IsVaccinatedAgainstRabies()
    {
        return RabiesVaccinated ? "Vaccinated" : "Not vaccinated";
    }
}
