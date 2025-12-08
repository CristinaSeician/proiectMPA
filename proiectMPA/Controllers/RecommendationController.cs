using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.ML;
using proiectMPA.Data;
using proiectMPA.Models;
using ProiectMPA;
using static ProiectMPA.PredictShapeModel;

namespace proiectMPA.Controllers
{
    public class RecommendationController : Controller
    {
        private readonly BeautyDbContext _context;

        public RecommendationController(BeautyDbContext context)
        {
            _context = context;
        }

        public IActionResult Form()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name");
            ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
            ViewData["StylistId"] = new SelectList(_context.Stylists, "Id", "Name");

            ViewData["Seasons"] = new SelectList(new[] { "Spring", "Summer", "Autumn", "Winter" });
            ViewData["Budgets"] = new SelectList(new[] { "Low", "Medium", "High" });
            ViewData["Lifestyles"] = new SelectList(new[] { "Minimalist", "Elegant", "Active" });
            ViewData["NailCondition"] = new SelectList(new[] { "Healthy", "Weak", "Damaged" });
            ViewData["PreviousStyle"] = new SelectList(new[] { "French", "Nude", "Glitter", "Color" });


            return View();
        }

        [HttpPost]
        public IActionResult Result(BeautyHistory model)
        {
            if (ModelState.IsValid)
            {
                model.PredictedColor ??= "";
                model.PredictedDuration ??= 0;
                // Pregătim input-ul pentru ML
                var mlInput = new PredictShapeModel.ModelInput
                {
                    Season = model.Season,
                    Budget = model.Budget,
                    LifeStyle = model.Lifestyle,
                    Nailcondition = model.NailCondition,
                    PreviousStyle = model.PreviousStyle
                };

                // Load the ML model
                MLContext mlContext = new MLContext();
                //ITransformer mlModel = mlContext.Model.Load(@"..\PredictShapeModel.mlnet", out var modelInputSchema);
                //var predEngine = mlContext.Model.CreatePredictionEngine<PredictShapeModel.ModelInput, PredictShapeModel.ModelOutput>(mlModel);
                var shapeModel = mlContext.Model.Load("PredictShapeModel.mlnet", out var _);
                var colorModel = mlContext.Model.Load("PredictColorModel.mlnet", out var _);
                var durationModel = mlContext.Model.Load("PredictDurationModel.mlnet", out var _);

                var shapeEngine = mlContext.Model.CreatePredictionEngine<PredictShapeModel.ModelInput, PredictShapeModel.ModelOutput>(shapeModel);
                var colorEngine = mlContext.Model.CreatePredictionEngine<PredictColorModel.ModelInput, PredictColorModel.ModelOutput>(colorModel);
                var durationEngine = mlContext.Model.CreatePredictionEngine<PredictDurationModel.ModelInput, PredictDurationModel.ModelOutput>(durationModel);

                // Create input for each model
                var shapeInput = new PredictShapeModel.ModelInput
                {
                    Season = model.Season,
                    Budget = model.Budget,
                    LifeStyle = model.Lifestyle,
                    Nailcondition = model.NailCondition,
                    PreviousStyle = model.PreviousStyle
                };

                var colorInput = new PredictColorModel.ModelInput
                {
                    Season = model.Season,
                    Budget = model.Budget,
                    LifeStyle = model.Lifestyle,
                    Nailcondition = model.NailCondition,
                    PreviousStyle = model.PreviousStyle
                };

                var durationInput = new PredictDurationModel.ModelInput
                {
                    Season = model.Season,
                    Budget = model.Budget,
                    LifeStyle = model.Lifestyle,
                    Nailcondition = model.NailCondition,
                    PreviousStyle = model.PreviousStyle
                };

                // Predictions
                var shapePrediction = shapeEngine.Predict(shapeInput);
                var colorPrediction = colorEngine.Predict(colorInput);
                var durationPrediction = durationEngine.Predict(durationInput);

                

                // Completează câmpurile ML în model
                model.PredictedShape = shapePrediction.PredictedLabel;
                model.PredictedColor = colorPrediction.PredictedLabel;
                //model.PredictedDuration = (int)durationPrediction.Score;
                model.PredictedDuration = (int)Math.Round(durationPrediction.Score);

                // Salvează în baza de date
                _context.BeautyHistories.Add(model);
                _context.SaveChanges();

                // ViewBag pentru afișare
                ViewBag.User = _context.Users.FirstOrDefault(u => u.Id == model.UserId)?.Name;
                ViewBag.Service = _context.Services.FirstOrDefault(s => s.Id == model.ServiceId)?.Name;
                ViewBag.Stylist = _context.Stylists.FirstOrDefault(st => st.Id == model.StylistId)?.Name;
                ViewBag.Season = model.Season;
                ViewBag.Budget = model.Budget;
                ViewBag.Lifestyle = model.Lifestyle;
                ViewBag.NailCondition = model.NailCondition;
                ViewBag.PreviousStyle = model.PreviousStyle;

                ViewBag.PredictedShape = model.PredictedShape;
                ViewBag.PredictedColor = model.PredictedColor;
                ViewBag.PredictedDuration = model.PredictedDuration;

                return View(model);
            }
            //dacă nu e valid, reîncarcă dropdown - urile
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name", _context.Users.First().Id);
            ViewData["ServiceId"] = new SelectList(_context.Services, "Id", "Name");
            ViewData["StylistId"] = new SelectList(_context.Stylists, "Id", "Name");
            ViewData["Seasons"] = new SelectList(new[] { "Spring", "Summer", "Autumn", "Winter" });
            ViewData["Budgets"] = new SelectList(new[] { "Low", "Medium", "High" });
            ViewData["Lifestyles"] = new SelectList(new[] { "Minimalist", "Elegant", "Active" });
            ViewData["NailCondition"] = new SelectList(new[] { "Healthy", "Weak", "Damaged" });
            ViewData["PreviousStyle"] = new SelectList(new[] { "French", "Nude", "Glitter", "Color" });

            return View("Form", model);
        }


    }
}