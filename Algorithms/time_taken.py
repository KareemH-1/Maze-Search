from time import perf_counter



def start_timer():
    return perf_counter()


def time_taken(start_time):
    return perf_counter() - start_time