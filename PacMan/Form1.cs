using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace PacMan
{
    public partial class Form1 : Form
    {
        #region Variables de GUI
        const int rows = 5;
        const int columns = 5;
        const int cellSize = 60;
        int marginLeft = 40;
        int marginTop = 30;
        Random rand = new Random();
        State agent = new State { X = 2, Y = 3 };
        enum CellType { Empty, Food, Trap }
        CellType[,] grid = new CellType[rows, columns];
        #endregion

        #region Variables de Q-Learning
        enum Action { Up, Down, Left, Right }
        Dictionary<(int x, int y, Action a), double> Q = new();
        double alpha = 0.1;
        double gamma = 0.9;   // descuento
        double epsilon = 0.2; // exploración
        #endregion
        public Form1()
        {
            InitializeComponent();
            InitGrid();
            this.DoubleBuffered = true;
        }

        #region Métodos para el Q-Learning
        double GetReward(CellType cell)
        {
            return cell switch
            {
                CellType.Food => 1,
                CellType.Trap => -1,
                _ => -0.01
            };
        }

       

        double GetQ(State s, Action a)
        {
            return Q.TryGetValue((s.X, s.Y, a), out var v) ? v : 0.0;
        }

        void SetQ(State s, Action a, double value)
        {
            Q[(s.X, s.Y, a)] = value;
        }

        double GetMaxQ(State s)
        {
            return Enum.GetValues<Action>().Max(a => GetQ(s, a));
        }
        Action ChooseAction(State s)
        {
            if (rand.NextDouble() < epsilon)
                return RandomAction();

            return BestAction(s);
        }
        Action RandomAction()
        {
            var actions = Enum.GetValues(typeof(Action)).Cast<Action>().ToList();
            return actions[rand.Next(actions.Count)];
        }
        Action BestAction(State s)
        {
            return Enum.GetValues(typeof(Action))
                .Cast<Action>()
                .OrderByDescending(a => GetQ(s, a))
                .First();
        }
        State ApplyAction(State s, Action a)
        {
            int x = s.X;
            int y = s.Y;

            switch (a)
            {
                case Action.Up: x--; break;
                case Action.Down: x++; break;
                case Action.Left: y--; break;
                case Action.Right: y++; break;
            }

            // evitar salir del tablero
            x = Math.Max(0, Math.Min(rows - 1, x));
            y = Math.Max(0, Math.Min(columns - 1, y));

            return new State { X = x, Y = y };
        }
        State GetRandomStart()
        {
            State s;

            do
            {
                s = new State
                {
                    X = rand.Next(0, rows),
                    Y = rand.Next(0, columns)
                };

            } while (GetCell(s) != CellType.Empty);

            return s;
        }
        bool IsTerminal(State s)
        {
            var cell = GetCell(s);
            return cell == CellType.Food || cell == CellType.Trap;
        }
        CellType GetCell(State s)
        {
            return grid[s.X, s.Y];
        }
      
        void StepLearning()
        {
            if (IsTerminal(agent))
            {
              
                Log($"[FIN] ({agent.X},{agent.Y})");
                return;
            }
            var current = new State { X = agent.X, Y = agent.Y };

            var action = ChooseAction(agent); // usa epsilon (explora)
            var nextState = ApplyAction(agent, action);
            var cell = GetCell(nextState);

            var reward = GetReward(GetCell(nextState));

            double currentQ = GetQ(agent, action);
            double maxNextQ = GetMaxQ(nextState);

            double newQ = currentQ + alpha * (reward + gamma * maxNextQ - currentQ);

            SetQ(agent, action, newQ);

            LogStep(current, action, nextState, cell, reward);

            agent = nextState;

            Invalidate();
        }
        #endregion

        #region Metodos para el GUI

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            int offsetX = marginLeft;
            int offsetY = marginTop;

            DrawGrid(g, marginLeft, marginTop);
            DrawFood(g, marginLeft, marginTop);
            DrawTrap(g, marginLeft, marginTop);
            DrawAgent(g, marginLeft, marginTop);
        }

        void InitGrid()
        {
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < columns; j++)
                    grid[i, j] = CellType.Empty;

            grid[2, 0] = CellType.Food;
            grid[1, 3] = CellType.Trap;
        }

        void DrawGrid(Graphics g, int offsetX, int offsetY)
        {
            for (int i = 0; i <= rows; i++)
                g.DrawLine(Pens.Black,
                    offsetX,
                    offsetY + i * cellSize,
                    offsetX + columns * cellSize,
                    offsetY + i * cellSize);

            for (int j = 0; j <= columns; j++)
                g.DrawLine(Pens.Black,
                    offsetX + j * cellSize,
                    offsetY,
                    offsetX + j * cellSize,
                    offsetY + rows * cellSize);
        }

        void DrawAgent(Graphics g, int offsetX, int offsetY)
        {

            int x = offsetX + agent.Y * cellSize;
            int y = offsetY + agent.X * cellSize;

            g.FillEllipse(Brushes.Blue, x + 15, y + 15, 30, 30);
        }

        void DrawFood(Graphics g, int offsetX, int offsetY)
        {
            int x = offsetX + 0 * cellSize;
            int y = offsetY + 2 * cellSize;

            g.FillEllipse(Brushes.Green, x + 10, y + 10, 40, 40);
        }

        void DrawTrap(Graphics g, int offsetX, int offsetY)
        {
            int x = offsetX + 3 * cellSize;
            int y = offsetY + 1 * cellSize;

            g.FillRectangle(Brushes.Red, x + 10, y + 10, 40, 40);
        }

        void SetRandomPosition()
        {
            do
            {
                agent.X = rand.Next(0, rows);
                agent.Y = rand.Next(0, columns);

            } while (
                (agent.X == 2 && agent.Y == 0) ||
                (agent.X == 1 && agent.Y == 3)
            );

        }

        void Log(string message)
        {
            rtxtbox.AppendText(message + Environment.NewLine);
        }
        void LogStep(State current, Action action, State next, CellType cell, double reward)
        {
            double q = GetQ(current, action);
            string msg = $"({current.X},{current.Y}) --{action}--> ({next.X},{next.Y}) | {cell} | R={reward} | Q={q:F4}";
            rtxtbox.AppendText(msg + Environment.NewLine);
        }
        #endregion
        private void btnReset_Click(object sender, EventArgs e)
        {
            SetRandomPosition();
            Invalidate();

        }

        private void btnPaso_Click(object sender, EventArgs e)
        {
            StepLearning();
        }
    }


}
class State
{
    public int X { get; set; }
    public int Y { get; set; }
}



