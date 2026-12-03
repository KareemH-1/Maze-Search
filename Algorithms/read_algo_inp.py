import json


filepath = "../data/data.json"


def readData():
    with open(filepath, "r") as input_file:
        data = json.load(input_file)

    start = data.get("start")
    if start is not None:
        data["start"] = tuple(start)

    for key in ("goals", "walls"):
        positions = data.get(key)
        if positions is not None:
            data[key] = [tuple(position) for position in positions]

    cost_entries = data.get("costs")
    if cost_entries is not None:
        costs = {}
        for row, column, cost in cost_entries:
            costs[(row, column)] = cost
        data["costs"] = costs

    return data