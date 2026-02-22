import React, { useState } from "react";
import 'bootstrap/dist/css/bootstrap.min.css';
import './App.css';
import LoginForm from './LoginForm';
import LoginAttemptList from './LoginAttemptList';

const App = () => {
  const [loginAttempts, setLoginAttempts] = useState([]);

  const handleLoginSubmit = ({ login, password }) => {
    const newAttempt = {
      id: Date.now(),
      login,
      password,
      timestamp: new Date().toLocaleString()
    };
    setLoginAttempts([newAttempt, ...loginAttempts]);
  };

  return (
    <div className="App">
      <div className="container py-5">
        <div className="row justify-content-center">
          <div className="col-md-6">
            <LoginForm onSubmit={handleLoginSubmit} />
            <LoginAttemptList attempts={loginAttempts} />
          </div>
        </div>
      </div>
    </div>
  );
};

export default App;
