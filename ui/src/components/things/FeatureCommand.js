"use client"
import Modal from "../modals/Modal";
import Form from "@rjsf/core";
import validator from "@rjsf/validator-ajv8";
import {useState} from "react";

export default function FeatureCommand({command, onSubmit}) {
    const [show, setShow] = useState(false);
    const [errors, setErrors] = useState([]);
    const [isSuccess, setSuccess] = useState(false);

    const onFormSubmit = async data => {
        try {
            await onSubmit(command.path, data.formData);
            setSuccess(true);
            setErrors([])
        } catch (e) {
            console.log(e);
            setSuccess(false)
            setErrors([e.message]);
        }
    }
    
    const closeModal = () => {
        setShow(false);
        setErrors([]);
        setSuccess(false);
    }
    
    return (<>
        <button onClick={() => setShow(true)}
                className="py-2 px-4 bg-blue-500 text-white rounded-md font-bold my-2 mr-2">{command.name}</button>
        <Modal show={show} onClose={() => closeModal()}>
            <h1 className="text-xl mb-8" >Command - {command.name}</h1>
            <div>
                {errors.length > 0 ?
                    <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded relative"
                         role="alert">
                        <strong className="font-bold">Error</strong>
                        <ul>
                            {errors.map((error, index) => <li key={index}>{error}</li>)}
                        </ul>
                    </div> : <></>}
                {isSuccess ?
                    <div>
                        <div className="bg-green-100 border border-green-400 text-green-700 px-4 py-3 rounded relative"
                             role="alert">
                            <strong className="font-bold">Success</strong>
                            <p>Command executed successfully</p>
                        </div>
                        <button onClick={() => closeModal()}
                                className="py-2 px-4 bg-blue-500 text-white rounded-md font-bold my-2 mr-2">Close
                        </button>
                    </div> : <></>
                }
            </div>
            {!isSuccess && <div>
                {command.argumentSchema && Object.keys(command.argumentSchema).length > 0 ? <Form
                        schema={command.argumentSchema}
                        validator={validator}
                        onSubmit={onFormSubmit}
                        onError={errors => setErrors(errors)}/> :
                    <div>
                        <button onClick={() => onFormSubmit(command)}
                                className="py-2 px-4 bg-blue-500 text-white rounded-md font-bold my-2 mr-2">Submit
                        </button>
                    </div>}
            </div>}
        </Modal>
    </>)
}
