namespace Homework.Libraries.Animal;

public class Dog : Animal, ICanSpeak
{
    private string _sound {get; set;}
    public Dog(string name,
                string sound) : base(name)
    {
        this._sound = sound;
    }

    public override string IsVaccinatedAgainstRabies()
    {
        string _str = base.IsVaccinatedAgainstRabies();
        return $"Dog {base.Id} is " + _str;
    }

    public string IsVaccinatedAgainstRabies(bool isGonna)
    {
        string _str = base.IsVaccinatedAgainstRabies();
        return $"Dog {base.Id} is " + _str + (isGonna ? " but gonna be" : 
        " not gonna be");
    }

    public string SesCikar()
    {
        return $"{base.name}: Dog said {_sound}";
    }
}
