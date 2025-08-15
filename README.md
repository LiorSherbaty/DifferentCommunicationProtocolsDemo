# .NET Communication Protocols Demo 🚀

This project demonstrates and compares the performance of three common communication patterns between microservices:

* **Synchronous HTTP/1.1** (The reliable standard)
* **gRPC with Protobuf** (The high-performance specialist)
* **Asynchronous RabbitMQ** (The resilient message broker)

Think of it as comparing different delivery services: a standard courier (HTTP), a high-speed private delivery service (gRPC), and the postal service (RabbitMQ). This demo allows you to see how fast each one is in a real-world, containerized .NET environment.

It's a perfect playground for understanding the trade-offs of each approach and a great project to discuss in technical interviews!

---

## Key Technologies
* **.NET 8**
* **Docker & Docker Compose**
* **ASP.NET Core Web API** (Receiver Service)
* **.NET Console App** (Sender Service)
* **RabbitMQ**
* **gRPC & Protobuf**

---

## Prerequisites
To run this project, you only need one thing installed on your machine:
* **Docker Desktop** - [Download for Windows, Mac, or Linux](https://www.docker.com/products/docker-desktop/)

---

## How to Run
Getting the entire environment up and running is as simple as one command.

1.  **Clone the repository:**
    ```bash
    git clone <your-repository-url>
    cd <your-repository-folder>
    ```

2.  **Build and run with Docker Compose:**
    ```bash
    docker-compose up --build
    ```
    This command will build the Docker images for both the sender and receiver services, and start all three containers (`senderapp`, `receiverapp`, `rabbitmq`). You will see logs from all services in this terminal window.

---

## How to Test
The `senderapp` is an interactive console. To use it, you need to attach your terminal to the running container.

1.  **Open a new, separate terminal window.** (Do not close the first one).

2.  **Attach to the sender container:**
    ```bash
    docker attach senderapp
    ```
    You should now see the application's prompt:
    ```
    Choose communication type:
    H - HTTP | R - RabbitMQ | P - PROTOBUF (gRPC) | Q - Quit
    >
    ```

3.  **Send messages:** Press `H`, `R`, or `P` and then `Enter` to send a message using the desired protocol. Run each type multiple times to get a good performance sample.

4.  **View the summary:** When you are finished, press `Q` and `Enter`. The application will print a detailed performance summary table and then exit.

5.  **Stop all services:** Go back to your first terminal window (the one running `docker-compose`) and press `Ctrl + C`.

---

## Understanding the Results
You might be surprised by the results! In this local environment, **HTTP might seem faster than gRPC**. This is expected and demonstrates a key performance concept: **"cold start" vs. "warm start"**.

* **gRPC/Protobuf** has a higher initial setup cost (the "cold start"). It needs to establish a complex HTTP/2 connection. Your first gRPC call will likely be the slowest of all. However, every subsequent call is incredibly fast.

* **HTTP** is simpler and has less overhead, making it very quick for single, small requests on a local network with zero latency.

* **RabbitMQ** will show a time of `0ms` or `1ms`. This is because it's asynchronous ("fire-and-forget"). You are only measuring the time it takes to hand the message to the local broker, not the full round-trip time.

In a real-world application with network latency, the efficiency of the established gRPC connection would make it significantly faster than HTTP for frequent communication.
