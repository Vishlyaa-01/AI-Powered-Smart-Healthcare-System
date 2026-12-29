
from pathlib import Path
import json

import joblib
import pandas as pd

from sklearn.model_selection import train_test_split
from sklearn.compose import ColumnTransformer
from sklearn.pipeline import Pipeline
from sklearn.impute import SimpleImputer
from sklearn.preprocessing import StandardScaler, OneHotEncoder
from sklearn.linear_model import LogisticRegression

BASE_DIR = Path(__file__).resolve().parent.parent
DATA_FILE = BASE_DIR / "data" / "processed" / "diabetes_with_bp.csv"
MODEL_DIR = BASE_DIR / "models"

FEATURES = [
    "RIDAGEYR",
    "RIAGENDR",
    "BMXBMI",
    "avg_systolic_bp",
    "avg_diastolic_bp"
]


def main():
    df = pd.read_csv(DATA_FILE)

    X = df[FEATURES]
    y = df["diabetes_target"]

    # Preserve the same training partition used
    # in earlier experiments.
    X_train, X_test, y_train, y_test = train_test_split(
        X,
        y,
        test_size=0.20,
        random_state=42,
        stratify=y
    )

    numeric_features = [
        "RIDAGEYR",
        "BMXBMI",
        "avg_systolic_bp",
        "avg_diastolic_bp"
    ]

    numeric_pipeline = Pipeline([
        ("imputer", SimpleImputer(strategy="median")),
        ("scaler", StandardScaler())
    ])

    categorical_pipeline = Pipeline([
        ("imputer", SimpleImputer(strategy="most_frequent")),
        ("encoder", OneHotEncoder(handle_unknown="ignore"))
    ])

    preprocessor = ColumnTransformer([
        ("numeric", numeric_pipeline, numeric_features),
        ("categorical", categorical_pipeline, ["RIAGENDR"])
    ])

    model = Pipeline([
        ("preprocessor", preprocessor),
        ("classifier", LogisticRegression(
            max_iter=1000,
            class_weight="balanced",
            random_state=42
        ))
    ])

    # Fit using training data only.
    model.fit(X_train, y_train)

    MODEL_DIR.mkdir(parents=True, exist_ok=True)

    model_path = MODEL_DIR / "diabetes_logistic_model.joblib"

    joblib.dump(model, model_path)

    # Save feature definitions and model information.
    metadata = {
        "model_name": "NHANES Diabetes History Classifier",
        "model_version": "1.0",
        "algorithm": "Logistic Regression",
        "features": FEATURES,
        "target": "Self-reported previous diabetes diagnosis",
        "dataset": "CDC NHANES 2017-2018",
        "training_samples": len(X_train),
        "reserved_test_samples": len(X_test),
        "random_state": 42,
        "clinical_use": False,
        "limitations": (
            "Educational research classifier. "
            "Not validated for diagnosis, screening, "
            "treatment decisions or future disease risk."
        )
    }

    metadata_path = MODEL_DIR / "model_metadata.json"

    with open(metadata_path, "w", encoding="utf-8") as file:
        json.dump(metadata, file, indent=4)

    print("Model training and saving completed!")
    print("Training samples:", len(X_train))
    print("Reserved test samples:", len(X_test))
    print("Model saved:", model_path)
    print("Metadata saved:", metadata_path)


if __name__ == "__main__":
    main()
