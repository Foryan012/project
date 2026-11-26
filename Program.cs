using Microsoft.ML;
using Microsoft.ML.Data;

// ---------- Код (инструкции верхнего уровня — обязательно в начале файла) ----------
var mlContext = new MLContext(seed: 42);

string dataPath = "data.csv";
IDataView dataView = mlContext.Data.LoadFromTextFile<StudyData>(
    path: dataPath,
    hasHeader: true,
    separatorChar: ',');

var split = mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2, seed: 42);

var pipeline = mlContext.Transforms.Concatenate("Features", nameof(StudyData.StudyHours))
    .Append(mlContext.Regression.Trainers.Sdca(
        labelColumnName: nameof(StudyData.Score),
        featureColumnName: "Features",
        maximumNumberOfIterations: 100));

ITransformer model = pipeline.Fit(split.TrainSet);

var metrics = mlContext.Regression.Evaluate(
    model.Transform(split.TestSet), labelColumnName: nameof(StudyData.Score));

Console.WriteLine($"MAE (чем меньше, тем лучше): {metrics.MeanAbsoluteError:F2}");
Console.WriteLine($"R²  (чем ближе к 1, тем лучше): {metrics.RSquared:F2}");
Console.WriteLine();

var predictionEngine = mlContext.Model.CreatePredictionEngine<StudyData, ScorePrediction>(model);

var single = predictionEngine.Predict(new StudyData { StudyHours = 5.5f });
Console.WriteLine($"5.5 ч подготовки -> прогноз оценки: {single.PredictedScore:F1}");

foreach (var h in new[] { 3f, 6f, 10f })
{
    var p = predictionEngine.Predict(new StudyData { StudyHours = h });
    Console.WriteLine($"{h} ч подготовки -> прогноз оценки: {p.PredictedScore:F1}");
}

// ---------- Классы данных (после кода — так тоже можно, и так ошибки нет) ----------
// Входная строка CSV: часы подготовки + оценка (целевая переменная)
public class StudyData
{
    [LoadColumn(0)]
    public float StudyHours { get; set; }

    [LoadColumn(1)]
    public float Score { get; set; }
}

// Сюда ML.NET положит предсказанное значение
public class ScorePrediction
{
    [ColumnName("Score")]
    public float PredictedScore { get; set; }
}