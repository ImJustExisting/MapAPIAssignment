using System.Collections.Generic;
using System.Linq;
using MapAPIAssignment.Models;

namespace MapAPIAssignment.Services
{
    public class MapService
    {
        private static Graph _map;

        
        public void SetMap(Graph map)
        {
            _map = map;
        }


        public Graph GetMap()
        {
            return _map;
        }


        public bool HasMap()
        {
            return _map != null;
        }


        public (string path, int distance) FindShortestPath(string from, string to)
        {
            var nodeIds = _map.Nodes.Select(n => n.Id).ToList();

            var distances = new Dictionary<string, int>();
            var previous = new Dictionary<string, string>();
            var unvisited = new List<string>(nodeIds);

            
            foreach (var id in nodeIds)
            {
                distances[id] = int.MaxValue;
            }

            distances[from] = 0;

            while (unvisited.Any())
            {
                var current = unvisited.OrderBy(n => distances[n]).First();
                unvisited.Remove(current);

                if (current == to)
                    break;

                foreach (var edge in _map.Edges)
                {
                    string neighbour = null;

                    
                    if (edge.FromId == current)
                        neighbour = edge.ToId;
                    else if (edge.ToId == current)
                        neighbour = edge.FromId;
                    else
                        continue;

                    
                    if (distances[current] == int.MaxValue)
                        continue;

                    var alt = distances[current] + edge.Weight;

                    if (alt < distances[neighbour])
                    {
                        distances[neighbour] = alt;
                        previous[neighbour] = current;
                    }
                }
            }

            
            var stack = new Stack<string>();
            var step = to;

            while (previous.ContainsKey(step))
            {
                stack.Push(step);
                step = previous[step];
            }

            stack.Push(from);

            return (string.Join("", stack), distances[to]);
        }
    }
}
