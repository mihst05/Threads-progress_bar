3 threads of execution, each with its own function, which modifies the progress of a progress bar.
When starting the application, one of the threads will already be running, the other two will be in the suspended state.
Each thread will correspond to a button that adapts to 2 situations:
1. if the thread is suspended, the button text will be “Resume” and when clicked, the thread execution will be resumed
2. if the thread is running, the button text will be “Suspend” and when clicked, the thread execution will be suspended
