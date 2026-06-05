import pandas as pd
import seaborn as sns
import matplotlib.pyplot as plt

data = pd.read_csv("creditcard.data set.csv")

sns.countplot(x="Class", data=data)
plt.title("Fraud vs Genuine Transactions")
plt.show()