# Use an official Python runtime as a parent image
FROM python:3.9-slim

# Set the working directory in the container
WORKDIR /app

RUN pip install requests
RUN pip install jinja2

# Copy the current directory contents into the container at /app
COPY . .

# Run the script when the container launches
CMD ["python", "updater.py"]
