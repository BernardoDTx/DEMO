'use client';
import Link from "next/link";
import Card from "../ui/cards/Card";
import AceEditor from "react-ace";
import Beautify from "ace-builds/src-noconflict/ext-beautify";


import "ace-builds/src-noconflict/mode-json";
import "ace-builds/src-noconflict/theme-github_dark";
import "ace-builds/src-noconflict/ext-language_tools";
import {useEffect, useRef, useState} from "react";

export default function ConnectionEditor({connection, onSubmit}) {
    const [value, setValue] = useState(JSON.stringify(connection));
    const editorRef = useRef();

    const onChange = (newValue) => {
        setValue(newValue);
        console.log(value);
    }

    useEffect(() => {
        Beautify.beautify(editorRef.current.editor.session);
    }, []);

    return (<div>
            <AceEditor
                width={"100%"}
                mode="json"
                theme="github"
                onChange={onChange}
                name={connection.id}
                defaultValue={value}
                commands={Beautify}
                ref={editorRef}
            />
            <button onClick={() => onSubmit(connection)}
                    className="py-2 px-4 bg-blue-500 text-white rounded-md font-bold my-2 mr-2">Save
            </button>
        </div>
    )
}
