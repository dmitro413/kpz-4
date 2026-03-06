namespace ClassLibrary
{
    public class Aircraft
    {
        public string Name;
        public bool IsTakingOff { get; set; }

        private CommandCentre _commandCentre;

        public Aircraft(string name, int size)
        {
            this.Name = name;
        }

        public void SetCommandCentre(CommandCentre commandCentre)
        {
            _commandCentre = commandCentre;
        }

        public void Land()
        {
            Console.WriteLine($"Aircraft {this.Name} is requesting to land.");
            _commandCentre.RequestLanding(this);
        }

        public void TakeOff()
        {
            Console.WriteLine($"Aircraft {this.Name} is requesting to take off.");
            IsTakingOff = true;
            _commandCentre.RequestTakeOff(this);
        }
    }

    public class Runway
    {
        public readonly Guid Id = Guid.NewGuid();

        public bool IsBusy { get; set; } = false;

        private CommandCentre _commandCentre;

        public void SetCommandCentre(CommandCentre commandCentre)
        {
            _commandCentre = commandCentre;
        }

        public bool CheckIsActive()
        {
            return IsBusy;
        }

        public void HighLightRed()
        {
            Console.WriteLine($"Runway {this.Id} is busy!");
        }

        public void HighLightGreen()
        {
            Console.WriteLine($"Runway {this.Id} is free!");
        }
    }

    public class CommandCentre
    {
        private List<Runway> _runways = new List<Runway>();
        private List<Aircraft> _aircrafts = new List<Aircraft>();

        private Dictionary<Aircraft, Runway> _aircraftRunwayMap = new Dictionary<Aircraft, Runway>();

        public CommandCentre(Runway[] runways, Aircraft[] aircrafts)
        {
            this._runways.AddRange(runways);
            this._aircrafts.AddRange(aircrafts);

            foreach (var a in _aircrafts) a.SetCommandCentre(this);
            foreach (var r in _runways) r.SetCommandCentre(this);
        }

        public void RequestLanding(Aircraft aircraft)
        {
            Console.WriteLine("CommandCentre: Checking runways...");

            var freeRunway = _runways.FirstOrDefault(r => !r.IsBusy);

            if (freeRunway != null)
            {
                Console.WriteLine($"CommandCentre: Aircraft {aircraft.Name} has landed.");
                freeRunway.IsBusy = true;
                freeRunway.HighLightRed();

                _aircraftRunwayMap[aircraft] = freeRunway;
                aircraft.IsTakingOff = false;
            }
            else
            {
                Console.WriteLine($"CommandCentre: Could not land, all runways are busy.");
            }
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            if (_aircraftRunwayMap.TryGetValue(aircraft, out Runway runway))
            {
                runway.IsBusy = false;
                runway.HighLightGreen();

                _aircraftRunwayMap.Remove(aircraft);
                Console.WriteLine($"CommandCentre: Aircraft {aircraft.Name} has took off.");
            }
            else
            {
                Console.WriteLine($"CommandCentre: Aircraft {aircraft.Name} is not on any runway, cannot take off.");
            }
        }
    }
}