namespace Homework.Libraries.Animal;

public class Duck : Animal, ICanSpeak
{
    private string _sound {get; set;}

    public Duck(string name,
                string sound) : base(name)
    {
        this._sound = sound;
    }

    public override string IsVaccinatedAgainstRabies()
    {
        return "A DUCK can not get Rabies as bird. So doesn't.";
    }

    public string SesCikar()
    {
        return $"{base.name}: Duck said {_sound} {base.Id} {_sound}"; 
    }
}

