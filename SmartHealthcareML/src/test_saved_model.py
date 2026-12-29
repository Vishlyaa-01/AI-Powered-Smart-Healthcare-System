
from pathlib import Path
import json

import joblib
import pandas as pd

BASE_DIR = Path(__file__).resolve().parent.parent

MODEL_FILE = (
    BASE_DIR / "models" /
    "diabetes_logistic_model.joblib"
)

METADATA_FILE = (
    BASE_DIR / "models" /
    "model_metadata.json"
)


def main():
    # Load only the model we created locally.
    model = joblib.load(MODEL_FILE)

    with open(METADATA_FILE, "r", encoding="utf-8") as file:
        metadata = json.load(file)

    # Fictional demonstration measurements.
    # NHANES gender coding:
    # 1 = Male, 2 = Female.
    sample = pd.DataFrame([{
        "RIDAGEYR": 55,
        "RIAGENDR": 1,
        "BMXBMI": 31.5,
        "avg_systolic_bp": 135,
        "avg_diastolic_bp": 85
    }])

    # Preserve feature order from model metadata.
    sample = sample[metadata["features"]]

    prediction = model.predict(sample)[0]
    probability = model.predict_proba(sample)[0][1]

    print("Saved model loaded successfully!")

    print("\nFictional input:")
    print(sample.to_string(index=False))

    print("\nPredicted class:", int(prediction))

    print(
        "Model score:",
        round(float(probability), 4)
    )

    print("\nClass definitions:")
    print("0 = No reported previous diagnosis")
    print("1 = Reported previous diagnosis")

    print(
        "\nIMPORTANT: This is an experimental "
        "classification score, not a medical "
        "diagnosis or validated disease-risk percentage."
    )


if __name__ == "__main__":
    main()
