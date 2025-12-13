
import React, { useState } from "react";
import './App.css';
import LoginForm from './LoginForm';
import LoginAttemptList from './LoginAttemptList';

const App = () => {
    const [loginAttempts, setLoginAttempts] = useState([]);
    const [counter, setcounter] = useState('');
    const handleLoginSubmit = ({ login, password }) => {
        setLoginAttempts(prev => [
            ...prev,
            { login, password, timestamp: new Date().toISOString() }
        ]);
        setcounter(counter++);
    };

    
    return (
        <div className="App">
            <LoginForm onSubmit={handleLoginSubmit} counter={ counter} />
            <LoginAttemptList attempts={loginAttempts} />
        </div>
    );
};

export default App;
