using SimulationEngine.Source.Helpers;
using SimulationEngine.Source.Systems;
using SimulationEngine.Source.Data.Geometry;
using SimulationEngine.Source.Enums.Logging;
using SimulationEngine.Source.Factories;
using SimulationEngine.Source.Data.Stats;
using SimulationEngine.Source.Enums.Stats;
using SimulationEngine.Source.Logistic;
using SimulationEngine.Source.Data.Commands;

namespace ConsoleTesting
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Game game = new(2, new Cell{ x=7,y=8});

            game.InitGame();

            KeyValuePair<Player, string>? p1 = game.RegisterPlayer("petyo", "Commanders.BasicSlow", new HashSet<string> { "Filler.1x4", "Filler.2x2", "Filler.2x1", "Filler.3x1", "Filler.1x5" });
            if (p1 == null) return;
            KeyValuePair<Player, string>? p2 = game.RegisterPlayer("stefcho", "Commanders.BasicSlow", new HashSet<string> { "Filler.1x4", "Filler.2x2", "Filler.2x1", "Filler.3x1", "Filler.1x5" });
            if (p2 == null) return;

            game.Play();

            /*EndTurn c1 = new(p1.Value.Key);
            EndTurn c2 = new(p2.Value.Key);
            if (c1.CanExecute())
            {
                c1.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player {p1.Value.Value} ended their turn");
            }
            if (c2.CanExecute())
            {
                c2.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player {p2.Value.Value} ended their turn");
            }*/


            PlaceSpecialUnit f1x4 = new(game.CurrentPlayer, game.CurrentPlayer.OfficerIds["Filler.1x4"], new Cell { x = 2, y = 1 });
            if (f1x4.CanExecute())
            {
                f1x4.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player placed f1x4");
            }

            PlaceSpecialUnit f2x2 = new(game.CurrentPlayer, game.CurrentPlayer.OfficerIds["Filler.2x2"], new Cell { x = 3, y = 4 });
            if (f2x2.CanExecute())
            {
                f2x2.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player placed f2x2");
            }

            PlaceSpecialUnit f2x1 = new(game.CurrentPlayer, game.CurrentPlayer.OfficerIds["Filler.2x1"], new Cell { x = 1, y = 5 });
            if (f2x1.CanExecute())
            {
                f2x1.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player placed f2x1");
            }

            PlaceSpecialUnit f3x1 = new(game.CurrentPlayer, game.CurrentPlayer.OfficerIds["Filler.3x1"], new Cell { x = 3, y = 2 });
            if (f3x1.CanExecute())
            {
                f3x1.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player placed f3x1");
            }

            PlaceSpecialUnit f1x5 = new(game.CurrentPlayer, game.CurrentPlayer.OfficerIds["Filler.1x5"], new Cell { x = 5, y = 3 });
            if (f1x5.CanExecute())
            {
                f1x5.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"Player placed 1x5");
            }

            game.CurrentPlayer.Board.Print();



            MoveCommand m = new(game.CurrentPlayer, new Cell { x = 4, y = 2 }, SimulationEngine.Source.Enums.EDirection.Left);
            if (m.CanExecute())
            {
                m.Execute();
                LogSystem.Log(ELogCategory.Command, ELogLevel.Display, $"moved");
            }


            Console.WriteLine("----------");

            game.CurrentPlayer.Board.Print();

            int s = 8;
        }
    }
}

