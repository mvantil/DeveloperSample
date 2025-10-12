import React, { useState } from "react";
import "./LoginAttemptList.css";

const LoginAttempt = (props) => <li {...props}>{props.children}</li>;

const LoginAttemptList = ({ attempts }) => {
	const [filter, setFilter] = useState('');

	const filteredAttempts = attempts.filter((name) =>
		name.toLowerCase().includes(filter.toLowerCase())
	);

	return (
		<div className="Attempt-List-Main">
			<p>Recent activity</p>
			<input type="text" placeholder="Filter..." value={filter} onChange={(e) => setFilter(e.target.value)} />
			<ul className="Attempt-List">
				{filteredAttempts.length > 0 ? (filteredAttempts.map((name, index) => (
					<LoginAttempt key={index}>{name}</LoginAttempt>
				))
				) : (
					<li>No Matching attempts</li>
				)}
			</ul>
		</div>
	);
}


export default LoginAttemptList;