
from pathlib import Path
from typing import Literal
import json

import joblib
import pandas as pd

from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, Field, ConfigDict


# Locate our existing trained model.
BASE_DIR = Path(__file__).resolve().parent.parent

MODEL_FILE = (
    BASE_DIR / "models" /
    "diabetes_logistic_model.joblib"
)

METADATA_FILE = (
    BASE_DIR / "models" /
    "model_metadata.json"
)


# Load only our locally trained model.
model = joblib.load(MODEL_FILE)

with open(METADATA_FILE, "r", encoding="utf-8") as file:
    metadata = json.load(file)


app = FastAPI(
    title="SmartHealthcare ML Prediction API",
    description=(
        "Educational machine-learning classification "
        "service using CDC NHANES 2017-2018 data."
    ),
    version="1.0.0"
)


# Validate inputs before passing them to the model.
class PredictionInput(BaseModel):
    model_config = ConfigDict(extra="forbid")

    age: int = Field(ge=20, le=80)

    gender: Literal[1, 2]

    bmi: float = Field(gt=0, le=100)

    systolic_bp: float = Field(gt=0, le=300)

    diastolic_bp: float = Field(gt=0, le=200)


@app.get("/health")
def health():
    return {
        "status": "ok",
        "model_loaded": True,
        "model_version": metadata["model_version"]
    }


@app.post("/predict")
def predict(data: PredictionInput):
    try:
        # Convert API inputs to training feature names.
        patient_data = pd.DataFrame([{
            "RIDAGEYR": data.age,
            "RIAGENDR": data.gender,
            "BMXBMI": data.bmi,
            "avg_systolic_bp": data.systolic_bp,
            "avg_diastolic_bp": data.diastolic_bp
        }])

        # Preserve the feature order used in training.
        patient_data = patient_data[metadata["features"]]

        # Run inference using the saved pipeline.
        predicted_class = int(
            model.predict(patient_data)[0]
        )

        model_score = float(
            model.predict_proba(patient_data)[0][1]
        )

        return {
            "model_name": metadata["model_name"],
            "model_version": metadata["model_version"],
            "predicted_class": predicted_class,
            "model_score": round(model_score, 4),
            "classification_target": (
                "Self-reported previous diabetes diagnosis"
            ),
            "disclaimer": (
                "Experimental research classification only. "
                "This output is not a diabetes diagnosis, "
                "validated individual risk estimate, "
                "or treatment recommendation."
            )
        }

    except Exception:
        # Do not expose internal model errors to clients.
        raise HTTPException(
            status_code=500,
            detail="Prediction could not be completed."
        )
