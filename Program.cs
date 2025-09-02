using Microsoft.ML;
using ML_App;
using System.Diagnostics;

PredictiveModel.ModelInput modelInput = new()
{
    UDI = 2F,
    Product_ID = @"L47181",
    Air_temperature__K_ = 298.2F,
    Process_temperature__K_ = 307.7F,
    Rotational_speed__rpm_ = 1408F,
    Torque__Nm_ = 46.3F,
    Tool_wear__min_ = 3F,


};

Console.WriteLine("Comparing actual Machine_Failure with predicted Machine_failure from sample data ...\n\n");

// Load model and predict output of sample data
var scoreWithLabel = PredictiveModel.PredictAllLabels(modelInput);

Console.WriteLine($"{"Class" , -40}{"Score", -20}");

foreach (var score in scoreWithLabel)
{
    Console.WriteLine($"{score.Key, -40} {score.Value, -20}");
    
}


var modelOutput = PredictiveModel.Predict(modelInput);

Console.WriteLine("Singke Prediction Result");
Console.WriteLine($"UDI:{modelOutput.UDI}");
Console.WriteLine($"Product_ID:{modelOutput.Product_ID}");
Console.WriteLine($"Air_temperature: {modelOutput.Air_temperature__K_}");
Console.WriteLine($"Process_temperature: {modelOutput.Process_temperature__K_}");
Console.WriteLine($"Rotational_speed: {modelOutput.Rotational_speed__rpm_}");
Console.WriteLine($"Torque: {modelOutput.Torque__Nm_}");
Console.WriteLine($"Tool_wear: {modelOutput.Tool_wear__min_}");
Console.WriteLine($"Machine_failure: {modelOutput.Machine_failure}");

Console.WriteLine("==== End of Process, hit any key to finish ====");
Console.ReadKey();