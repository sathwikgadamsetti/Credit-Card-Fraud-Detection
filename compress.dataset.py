import pandas as pd

df = pd.read_csv("creditcard.data set.csv")

# Take first 20,000 rows
small_df = df.head(20000)

small_df.to_csv("creditcard_small.csv", index=False)

print("Dataset saved!")