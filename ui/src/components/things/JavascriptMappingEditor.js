'use client';
import AceEditor from "react-ace";
import Beautify from "ace-builds/src-noconflict/ext-beautify";
import {useEffect, useRef} from "react";

import "ace-builds/src-noconflict/mode-javascript";
import "ace-builds/src-noconflict/theme-github_dark";
import "ace-builds/src-noconflict/ext-language_tools";

export default function JavascriptMappingEditor({id, javascript, onSubmit}) {
    const editorRef = useRef();
    const newJavascript = javascript?.replace('\n','')?.replace(' ','') ?? '';
    
    console.log(javascript)

    const onChange = (newValue) => {
        const miniJavascript = newValue.replace('\n','').replace(' ','');
        
        if(miniJavascript !== newJavascript)
            onSubmit(miniJavascript);
    }

    useEffect(() => {
        Beautify.beautify(editorRef.current.editor.session);
    }, []);

    return (<div>
        <AceEditor
            width="100%"
            mode="json"
            theme="github"
            onChange={onChange}
            name={id}
            defaultValue={newJavascript}
            commands={Beautify}
            ref={editorRef}
        />
        <button onClick={() => onSubmit(connection)}
                className="py-2 px-4 bg-blue-500 text-white rounded-md font-bold my-2 mr-2">Save
        </button>
    </div>)
}
