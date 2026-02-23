import React, { useState } from "react";
import './LoginForm.css';

const LoginForm = ({ onSubmit }) => {

	// local state for loginId and password
	const [loginId, setLoginId] = useState('');
	const [password, setPassword] = useState('');

	const handleSubmit = (event) => {
		event.preventDefault();

		// Disabled the continue button if both values are not provided
		// But this step can be extended for more validations purpose.
		if (!loginId || !password) return;

		// callback to App.js onSubmit with element values of loginId and password
		onSubmit({ loginId, password });

		// clearing out both fields but can ask POM about more qns on behavior
		// like on failure should it persist userId/loginId but clear out password etc etc.
		setLoginId('');
		setPassword('');
	}

	// Renamed continue to submit, also disabled if either loginId or password is missing
	// moved the submit handler from button to form level
	return (
		<form className="form" onClick={handleSubmit}>
			<h1>Login</h1>

			<label htmlFor="name">Name</label>
			<input type="text"
				id="name"
				value={loginId}
				onChange={(e) => setLoginId(e.target.value)}
			/>
			<label htmlFor="password">Password</label>
			<input type="password" id="password"
				value={password}
				onChange={(e) => setPassword(e.target.value)}
			/>
			<button type="submit" disabled={!loginId || !password}>Submit</button>
		</form>
	)
}

export default LoginForm;