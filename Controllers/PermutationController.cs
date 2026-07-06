using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CombinationGenerator.Models;
using CombinationGenerator.Services;
using System.Text.Json;

namespace CombinationGenerator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PermutationController : ControllerBase
    {
        private readonly PermutationEngine _engine;
        private const string SessionKey = "UserPermutationState";
        public PermutationController(PermutationEngine engine)
        {
            _engine = engine;
        }

        [HttpPost("start")]
        public IActionResult Start([FromQuery] int n)
        {
            if (n < 1 || n > 20)
            {
                return BadRequest("הערך של n חייב להיות מספר שלם בין 1 ל-20.");
            }

            try
            {
                long total = _engine.CalculateTotalPermutations(n);

                int[] initialArray = Enumerable.Range(1, n).ToArray();

                var state = new PermutationState
                {
                    N = n,
                    TotalPermutations = total,
                    CurrentIndex = 0,
                    CurrentArray = initialArray,
                    IsInitialized = false 
                };

                SaveStateToSession(state);

                return Ok(new { totalPermutations = total });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"שגיאה פנימית בשרת: {ex.Message}");
            }
        }

        [HttpGet("next")]
        public IActionResult GetNext()
        {
            var state = GetStateFromSession();
            if (state == null)
            {
                return BadRequest("לא נמצא סשן פעיל. יש לקרוא ל-StartAPI תחילה.");
            }

            if (!state.IsInitialized)
            {
                state.IsInitialized = true;
                state.CurrentIndex = 0; 
                
                SaveStateToSession(state);

                return Ok(new {
                    combination = state.CurrentArray,
                    serialNumber = state.CurrentIndex + 1
                });
            }

            bool hasNext = _engine.GetNextPermutation(state.CurrentArray);

            if (!hasNext)
            {
              
                return Ok(new { message = "אין יותר קומבינציות" });
            }

            
            state.CurrentIndex++;
            SaveStateToSession(state);

            return Ok(new {
                combination = state.CurrentArray,
                serialNumber = state.CurrentIndex + 1
            });
        }

        [HttpGet("all")]
        public IActionResult GetAll([FromQuery] int pageSize, [FromQuery] long pageNumber)
        {
            var state = GetStateFromSession();
            if (state == null)
            {
                return BadRequest("לא נמצא סשן פעיל. יש לקרוא ל-StartAPI תחילה.");
            }

            if (pageSize <= 0 || pageNumber <= 0)
            {
                return BadRequest("גודל דף ומספר דף חייבים להיות גדולים מ-0.");
            }

            // הגנה מפני קריסה: אם מנסים לגשת לעמוד שהוא מעבר לכמות הפרמוטציות המקסימלית,
            // או מספר אסטרונומי אחר, נקטום אותו לעמוד האחרון האפשרי באופן הגיוני
            long maxPagePossible = (long)Math.Ceiling((double)state.TotalPermutations / pageSize);
            if (pageNumber > maxPagePossible)
            {
                pageNumber = maxPagePossible > 0 ? maxPagePossible : 1;
            }

            // עכשיו החישוב בטוח לחלוטין ולא יגרום ל-Overflow
            long startIndex = (pageNumber - 1) * pageSize;

            if (startIndex >= state.TotalPermutations || startIndex < 0)
            {
                return Ok(new { items = new List<object>(), totalItems = state.TotalPermutations });
            }

            var pageResults = new List<object>();

            for (int i = 0; i < pageSize; i++)
            {
                long globalIndex = startIndex + i;
                if (globalIndex >= state.TotalPermutations) break;

                int[] perm = _engine.GetPermutationAtIndex(state.N, globalIndex);

                pageResults.Add(new
                {
                    combination = perm,
                    serialNumber = globalIndex + 1
                });
            }

            if (pageResults.Count > 0)
            {
                var lastItem = (dynamic)pageResults.Last();
                state.CurrentArray = lastItem.combination;
                state.CurrentIndex = lastItem.serialNumber - 1;
                state.IsInitialized = true;
                SaveStateToSession(state);
            }

            return Ok(new
            {
                items = pageResults,
                totalItems = state.TotalPermutations
            });
        }
        [HttpGet("current")]
        public IActionResult GetCurrent()
        {
            var state = GetStateFromSession();
            if (state == null)
            {
                return BadRequest("לא נמצא סשן פעיל.");
            }

            return Ok(new
            {
                combination = state.CurrentArray,
                serialNumber = state.CurrentIndex + (state.IsInitialized ? 1 : 0)
            });
        }

        private void SaveStateToSession(PermutationState state)
        {
            var json = JsonSerializer.Serialize(state);
            HttpContext.Session.SetString(SessionKey, json);
        }

        private PermutationState? GetStateFromSession()
        {
            var json = HttpContext.Session.GetString(SessionKey);
            return json == null ? null : JsonSerializer.Deserialize<PermutationState>(json);
        }


    }
}