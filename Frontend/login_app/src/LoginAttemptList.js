import React, { useState } from "react";

const LoginAttempt = (props) => <li className="list-group-item" {...props}>{props.children}</li>;

const LoginAttemptList = (props) => {
	const [filter, setFilter] = useState("");
	const [visiblePasswords, setVisiblePasswords] = useState({});

	const filteredAttempts = props.attempts.filter(attempt =>
		attempt.login.toLowerCase().includes(filter.toLowerCase())
	);

	const togglePasswordVisibility = (id) => {
		setVisiblePasswords(prev => ({
			...prev,
			[id]: !prev[id]
		}));
	};

	const getMaskedPassword = (password) => {
		return '*'.repeat(password.length);
	};

	return (
		<div className="card p-4">
			<h5 className="card-title mb-3">Recent activity</h5>
			<input
				type="text"
				className="form-control mb-3"
				placeholder="Filter by name..."
				value={filter}
				onChange={(e) => setFilter(e.target.value)}
			/>
			<ul className="list-group">
				{filteredAttempts.length === 0 ? (
					<LoginAttempt>No login attempts</LoginAttempt>
				) : (
					filteredAttempts.map(attempt => (
						<LoginAttempt key={attempt.id}>
							<div className="mb-2">
								<strong>Username:</strong> {attempt.login}
							</div>
							<div className="mb-2">
								<strong>Password:</strong> 
								<span style={{ marginLeft: '8px', marginRight: '8px' }}>
									{visiblePasswords[attempt.id] ? attempt.password : getMaskedPassword(attempt.password)}
								</span>
								<button
									type="button"
									className="btn btn-link btn-sm p-0"
									onClick={() => togglePasswordVisibility(attempt.id)}
									style={{ 
										textDecoration: 'none', 
										color: '#0d6efd',
										fontSize: '14px',
										verticalAlign: 'baseline'
									}}
								>
									{visiblePasswords[attempt.id] ? '(hide)' : '(show)'}
								</button>
							</div>
							<div className="text-muted small">
								{attempt.timestamp}
							</div>
						</LoginAttempt>
					))
				)}
			</ul>
		</div>
	);
};

export default LoginAttemptList;