
from pathlib import Path

import pandas as pd

from sklearn.model_selection import (
    train_test_split,
    StratifiedKFold,
    cross_validate
)
from sklearn.compose import ColumnTransformer
from sklearn.pipeline import Pipeline
from sklearn.impute import SimpleImputer
from sklearn.preprocessing import (
    StandardScaler,
    OneHotEncoder
)
from sklearn.linear_model import LogisticRegression

BASE_DIR = Path(__file__).resolve().parent.parent

DATA_FILE = (
    BASE_DIR / "data" / "processed" /
    "diabetes_with_bp.csv"
)


def build_model(features):
    numeric_features = [
        feature for feature in features
        if feature != "RIAGENDR"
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

    return Pipeline([
        ("preprocessor", preprocessor),
        ("classifier", LogisticRegression(
            max_iter=1000,
            class_weight="balanced",
            random_state=42
        ))
    ])


def main():
    df = pd.read_csv(DATA_FILE)

    feature_sets = {
        "Model A - 3 Features": [
            "RIDAGEYR",
            "RIAGENDR",
            "BMXBMI"
        ],
        "Model B - 5 Features": [
            "RIDAGEYR",
            "RIAGENDR",
            "BMXBMI",
            "avg_systolic_bp",
            "avg_diastolic_bp"
        ]
    }

    y = df["diabetes_target"]

    # Same training partition for both models.
    train_indices, _ = train_test_split(
        df.index,
        test_size=0.20,
        random_state=42,
        stratify=y
    )

    cv = StratifiedKFold(
        n_splits=5,
        shuffle=True,
        random_state=42
    )

    scoring = {
        "roc_auc": "roc_auc",
        "recall": "recall",
        "precision": "precision",
        "f1": "f1",
        "accuracy": "accuracy"
    }

    for name, features in feature_sets.items():
        X_train = df.loc[train_indices, features]
        y_train = y.loc[train_indices]

        model = build_model(features)

        results = cross_validate(
            model,
            X_train,
            y_train,
            cv=cv,
            scoring=scoring,
            n_jobs=1
        )

        print("\n" + name)
        print("-" * 40)

        for metric in scoring:
            scores = results["test_" + metric]

            print(
                metric,
                "Mean:", round(scores.mean(), 4),
                "Std:", round(scores.std(), 4)
            )


if __name__ == "__main__":
    main()
