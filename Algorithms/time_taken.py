from time import perf_counter



def start_timer():
    return perf_counter()


def time_taken(start_time):
    elapsed_seconds = perf_counter() - start_time
    
    if elapsed_seconds >= 1:
        return f"{elapsed_seconds:.2f} seconds"
    return f"{elapsed_seconds * 1000:.2f} milliseconds"