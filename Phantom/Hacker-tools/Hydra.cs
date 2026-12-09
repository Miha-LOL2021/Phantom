namespace Phantom
{
    internal sealed class Hydra
    {
        private readonly List<IHydraTool> _tools = new List<IHydraTool>();
        private readonly List<CrackResult> _attackHistory;

        public Hydra(List<CrackResult> cracks)
        {
            if (cracks == null)
                throw new ArgumentNullException(nameof(cracks));

            foreach (CrackResult crack in cracks)
                if (crack == null)
                    throw new ArgumentException(nameof(cracks) + " must have a nonnullable values", nameof(cracks));

            _attackHistory = new List<CrackResult>(cracks);
        }

        public IReadOnlyList<IHydraTool> Tools => _tools;
        public IReadOnlyList<CrackResult> AttackResultHistory => _attackHistory;

        public void AddTool(IHydraTool tool)
        {
            if (tool == null)
                throw new ArgumentNullException(nameof(tool));

            _tools.Add(tool);
            _tools.Sort((a, b) => a.NumberOfAttempts.CompareTo(b.NumberOfAttempts));
        }

        public void RemoveTool(IHydraTool tool)
        {
            if (tool == null)
                throw new ArgumentNullException(nameof(tool));

            _tools.Remove(tool);
        }

        public CrackResult Attack(ILoginer target, CancellationToken token)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (_tools.Count == 0)
                throw new NoToolsAddedException("Attack cannot be done without adding at least one tool");
            
            CrackResult result = new CrackResult(false, null);

            foreach (IHydraTool tool in _tools)
            {
                result = tool.Crack(target, token);

                _attackHistory.Add(result);

                if (result.IsSuccessful)
                    break;
            }

            return result;
        }

        public override string ToString()
        {
            return $"Count of tools:{_tools.Count}, Count of attempts:{_attackHistory.Count}";
        }
    }
}