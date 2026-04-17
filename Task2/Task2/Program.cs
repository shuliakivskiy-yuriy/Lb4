using System;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.Mediator
{
    public interface ICommandCentre
    {
        void RequestLanding(Aircraft aircraft);
        void RequestTakeOff(Aircraft aircraft);
    }

    public class Runway
    {
        public readonly Guid Id = Guid.NewGuid();

        public bool IsBusy { get; set; } = false;

        private ICommandCentre _commandCentre;

        public Runway(ICommandCentre commandCentre)
        {
            _commandCentre = commandCentre;
        }

        public void HighLightRed()
        {
            Console.WriteLine($"Runway {Id.ToString().Substring(0, 6)}... is busy!");
        }

        public void HighLightGreen()
        {
            Console.WriteLine($"Runway {Id.ToString().Substring(0, 6)}... is free!");
        }
    }

    public class Aircraft
    {
        public string Name { get; }
        public bool IsTakingOff { get; set; }

        private ICommandCentre _commandCentre;

        public Aircraft(string name, ICommandCentre commandCentre)
        {
            Name = name;
            _commandCentre = commandCentre;
        }

        public void Land()
        {
            Console.WriteLine($"Aircraft {Name} is requesting landing.");
            _commandCentre.RequestLanding(this);
        }

        public void TakeOff()
        {
            Console.WriteLine($"Aircraft {Name} is requesting take-off.");
            _commandCentre.RequestTakeOff(this);
        }
    }

    public class CommandCentre : ICommandCentre
    {
        private List<Runway> _runways = new List<Runway>();
        private List<Aircraft> _aircrafts = new List<Aircraft>();

        private Dictionary<Aircraft, Runway> _aircraftRunwayMap = new Dictionary<Aircraft, Runway>();

        public void AddRunway(Runway runway)
        {
            _runways.Add(runway);
        }

        public void AddAircraft(Aircraft aircraft)
        {
            _aircrafts.Add(aircraft);
        }

        public void RequestLanding(Aircraft aircraft)
        {
            Console.WriteLine($"[Command Centre] Checking runways for {aircraft.Name}...");

            var freeRunway = _runways.FirstOrDefault(r => !r.IsBusy);

            if (freeRunway != null)
            {
                freeRunway.IsBusy = true;
                _aircraftRunwayMap[aircraft] = freeRunway;

                Console.WriteLine($"Aircraft {aircraft.Name} has landed.");
                freeRunway.HighLightRed();
            }
            else
            {
                Console.WriteLine($"Could not land, all runways are busy.");
            }
        }

        public void RequestTakeOff(Aircraft aircraft)
        {
            if (_aircraftRunwayMap.TryGetValue(aircraft, out Runway runway))
            {
                aircraft.IsTakingOff = true;
                Console.WriteLine($"Aircraft {aircraft.Name} is taking off.");

                runway.IsBusy = false;
                _aircraftRunwayMap.Remove(aircraft);
                runway.HighLightGreen();

                Console.WriteLine($"Aircraft {aircraft.Name} has took off.");
                aircraft.IsTakingOff = false;
            }
            else
            {
                Console.WriteLine($"[Command Centre] Error: Aircraft {aircraft.Name} is not on any runway.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var commandCentre = new CommandCentre();

            var runway1 = new Runway(commandCentre);
            var runway2 = new Runway(commandCentre);

            var aircraft1 = new Aircraft("Boeing-747", commandCentre);
            var aircraft2 = new Aircraft("Airbus-A320", commandCentre);
            var aircraft3 = new Aircraft("Cessna-172", commandCentre);

            commandCentre.AddRunway(runway1);
            commandCentre.AddRunway(runway2);
            commandCentre.AddAircraft(aircraft1);
            commandCentre.AddAircraft(aircraft2);
            commandCentre.AddAircraft(aircraft3);


            Console.WriteLine("1. ПОСАДКА ЛIТАКIВ:");
            aircraft1.Land();
            Console.WriteLine();

            aircraft2.Land();
            Console.WriteLine();

            aircraft3.Land();
            Console.WriteLine();

            Console.WriteLine("2. ЗЛIТ ЛIТАКА:");
            aircraft1.TakeOff();
            Console.WriteLine();

            Console.WriteLine("3. ПОВТОРНА ПОСАДКА:");
            aircraft3.Land();

            Console.ReadLine();
        }
    }
}