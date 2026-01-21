using Microsoft.AspNetCore.Mvc;
using MapAPIAssignment.Models;
using MapAPIAssignment.Services;
using MapAPIAssignment.Security;
using System.Linq;

namespace MapAPIAssignment.Controllers
{
    [ApiController]
    [Route("api/map")]
    public class MapController : ControllerBase
    {
        private readonly MapService _mapService;

        public MapController(MapService mapService)
        {
            _mapService = mapService;
        }


        [HttpPost("SetMap")]
        [ApiKey("FS_ReadWrite")]
        public IActionResult SetMap([FromBody] Graph map)
        {
            if (map == null || map.Nodes == null || map.Edges == null)
                return BadRequest("Map data is missing");

            _mapService.SetMap(map);
            return Ok();
        }


        [HttpGet("GetMap")]
        [ApiKey("FS_Read")]
        public IActionResult GetMap()
        {
            if (!_mapService.HasMap())
                return BadRequest("Map has not been set");

            return Ok(_mapService.GetMap());
        }

        

        [HttpGet("ShortestRoute")]
        [ApiKey("FS_Read")]
        public IActionResult ShortestRoute(string from, string to)
        {
            if (!_mapService.HasMap())
                return BadRequest("Map has not been set");

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                return BadRequest("Missing parameters");

            var map = _mapService.GetMap();

            
            if (!map.Nodes.Any(n => n.Id == from) ||
                !map.Nodes.Any(n => n.Id == to))
            {
                return BadRequest("Unknown node");
            }

            var result = _mapService.FindShortestPath(from, to);
            return Ok(result.path);
        }

        

        [HttpGet("ShortestDistance")]
        [ApiKey("FS_Read")]
        public IActionResult ShortestDistance(string from, string to)
        {
            if (!_mapService.HasMap())
                return BadRequest("Map has not been set");

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
                return BadRequest("Missing parameters");

            var map = _mapService.GetMap();

            
            if (!map.Nodes.Any(n => n.Id == from) ||
                !map.Nodes.Any(n => n.Id == to))
            {
                return BadRequest("Unknown node");
            }

            var result = _mapService.FindShortestPath(from, to);
            return Ok(result.distance);
        }
    }
}
