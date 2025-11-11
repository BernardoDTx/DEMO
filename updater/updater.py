import os
import requests
import json
import random
from jinja2 import Environment, FileSystemLoader

# Auth environment variables
api_url_keycloak = os.getenv('API_URL_KEYCLOAK')
client_id = os.getenv('KEYCLOAK_CLIENT_ID', 'Tenant-Manager-Service')
client_secret = os.getenv('KEYCLOAK_CLIENT_SECRET')
username = os.getenv('KEYCLOAK_CLIENT_USERNAME')
password = os.getenv('KEYCLOAK_CLIENT_PASSWORD')

# Directory where the updater is running
actualDir = os.getenv('ACTUAL_DIR', '/app')
jinjaTemplatesFolder = 'connectionTemplates'

# Ditto environment variables
ditto_version_prefix = os.getenv('DITTO_VERSION_PREFIX', 'api/2')
ditto_gateway = os.getenv('DITTO_GATEWAY_URL', 'http://gateway:8080')

# Connections environment variables
connection_queue_client_id = os.getenv('CONNECTION_QUEUE_CLIENT_ID', 'DigitalTwinService')
connection_queue_client_secret = os.getenv('CONNECTION_QUEUE_CLIENT_SECRET')
connection_queue_uri = os.getenv('CONNECTION_QUEUE_URI', 'http://resources-queue-test:5000')
connection_mqtt_uri = os.getenv('CONNECTION_MQTT_URI', 'tcp://mqtt:1883')
connection_mqtt_ca = os.getenv('CONNECTION_MQTT_CA', '')
connection_mqtt_shared_group = os.getenv('CONNECTION_MQTT_SHARED_GROUP', f'ditto-group-{random.randint(1, 1000)}')
connection_mqtt_consumer_count = os.getenv('CONNECTION_MQTT_CONSUMER_COUNT', 2)
connection_mqtt_client_count = os.getenv('CONNECTION_MQTT_CLIENT_COUNT', 2)

# URL directory for API endpoints
url_directory = {}
url_directory['policies'] = f"{ditto_gateway}/{ditto_version_prefix}/policies"
url_directory[jinjaTemplatesFolder] = f"{ditto_gateway}/{ditto_version_prefix}/connections"

# Constants
queue_connection_template = 'queueConnection.jinja'
mqtt_connection_template = 'mqttConnection.jinja'
queue_connection_id = '008affe7-7851-4f39-8db7-e079548a7c01'
mqtt_connection_id = '9b5de580-a5d9-41cc-9bb7-18e3126eff7f'

# Function to read data from a file
def read_data_from_file(file_path):
    with open(file_path, 'r') as file:
        data = file.read()
    return data

def send_request(api_url, put_data, type, headers=None):
    try:
        if type == 'POST':
            response = requests.post(api_url, data=put_data, headers=headers)
        else:
            response = requests.put(api_url, data=put_data, headers=headers)
        
        # Check if the request was successful
        if response.status_code > 399:
            print(f"Failed with status code: {response.status_code}\n")

        print("Response:", response.text)

        return response
    except Exception as e:
        print(f"An error occurred for {put_data}: {e}")

def load_jinja_templates(env, filename):
    template = env.get_template(filename)
    output = None
    id = None

    if filename == queue_connection_template:
        output = template.render(
            uri = connection_queue_uri,
            clientId = connection_queue_client_id,
            clientSecret = connection_queue_client_secret,
            tokenEndpoint = api_url_keycloak
        )
        id = queue_connection_id
    elif filename == mqtt_connection_template:
        output = template.render(
            uri = connection_mqtt_uri,
            ca = connection_mqtt_ca,
            sharedGroup = connection_mqtt_shared_group,
            consumerCount = connection_mqtt_consumer_count,
            clientCount = connection_mqtt_client_count
        )
        print(f"output: {output}")
        id = mqtt_connection_id
    
    return output, id

# Function to process all JSON files in a directory
def process_json_files_in_directory(key, api_url, headers=None):
    directory_path = f"{actualDir}/{key}"
    print(f"key: {key}")
    if key == jinjaTemplatesFolder:
        env = Environment(loader = FileSystemLoader(key))
    else:
        env= None

    for filename in os.listdir(directory_path):
        if filename.endswith(".json"):  # Only process .json files
            file_path = os.path.join(directory_path, filename)
            id = filename.replace('.json', '')
            id = id.replace('.', ':')
            print(f"Processing file: {id}")
            
            # Read data from the file
            put_data = read_data_from_file(file_path)           
        else:
            put_data, id = load_jinja_templates(env, filename)

        if put_data is not None:
            try:
                put_data = json.loads(put_data)
            except json.JSONDecodeError:
                print(f"Error: Invalid JSON format in the file {filename}")
                continue
                
            send_request(f"{api_url}/{id}", json.dumps(put_data), 'PUT', headers)
            # print(f"Sending PUT request to {api_url}/{id} with data: {put_data}")

if __name__ == "__main__":
    headersToken = {
        'Content-Type': 'application/x-www-form-urlencoded'
    }

    data = {
        'grant_type': 'password',
        'client_id': client_id,
        'client_secret': client_secret,
        'username': username,
        'password': password
    }

    response = send_request(api_url_keycloak, data, 'POST', headersToken)

    if response.status_code < 300:
        access_token = response.json().get('access_token')

        headers = {

            'Content-Type': 'application/json',
            'Authorization': f'Bearer {access_token}'
        }

        # Process all JSON files in the directory
        for key in url_directory:
            process_json_files_in_directory(key, url_directory[key], headers)