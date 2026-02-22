import React, { useState } from "react";

const LoginForm = (props) => {
	const [login, setLogin] = useState("");
	const [password, setPassword] = useState("");
	const [errors, setErrors] = useState({});

	const validate = () => {
		const newErrors = {};

		if (login.length < 4) {
			newErrors.login = "Name must be at least 4 characters";
		}

		if (password.length < 6) {
			newErrors.password = "Password must be at least 6 characters";
		}

		return newErrors;
	};

	const handleSubmit = (event) => {
		event.preventDefault();
		const newErrors = validate();

		if (Object.keys(newErrors).length === 0) {
			props.onSubmit({ login, password });
			setLogin("");
			setPassword("");
			setErrors({});
		} else {
			setErrors(newErrors);
		}
	};

	return (
		<form onSubmit={handleSubmit} className="card p-4 mb-4">
			<h1 className="card-title mb-4 text-center">Login</h1>
			<div className="mb-3">
				<label htmlFor="name" className="form-label">Name</label>
				<small className="d-block text-muted mb-2">Minimum 4 characters required</small>
				<input
					type="text"
					id="name"
					className={`form-control ${errors.login ? 'is-invalid' : ''}`}
					value={login}
					onChange={(e) => setLogin(e.target.value)}
					placeholder="Enter your name"
				/>
				{errors.login && <div className="invalid-feedback d-block">{errors.login}</div>}
			</div>
			<div className="mb-4">
				<label htmlFor="password" className="form-label">Password</label>
				<small className="d-block text-muted mb-2">
					Minimum 6 characters required
				</small>
				<input
					type="password"
					id="password"
					className={`form-control ${errors.password ? 'is-invalid' : ''}`}
					value={password}
					onChange={(e) => setPassword(e.target.value)}
					placeholder="Enter your password"
				/>
				{errors.password && <div className="invalid-feedback d-block">{errors.password}</div>}
			</div>
			<button type="submit" className="btn btn-success btn-lg w-100">Continue</button>
		</form>
	);
};

export default LoginForm;