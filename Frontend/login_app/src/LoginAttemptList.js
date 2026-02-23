import React, { useState } from "react";
import "./LoginAttemptList.css";

// TODO: type check should be enabled to identify compile time errors.

// export interface IAttempt {
// 	id: string;
// 	loginId: string;
// 	password: string;
//  date: string
// }

const LoginAttempt = ({ loginId, date }) => <li>
	{loginId} ({date})
</li>;


const LoginAttemptList = ({ attempts }) => { // attempts: List<IAttempt>
	const [filter, setFilter] = useState('');

	const filteredAttempts = attempts.filter(attempt =>
		attempt.loginId.toLowerCase().includes(filter.toLowerCase())
	);
	const hasAttempts = filteredAttempts.length > 0;

	// disabled the filter input if no attamepts exists.
	return (
		<div className="Attempt-List-Main">
			<p>Recent activity</p>
			<input
				type="input"
				placeholder="Filter..."
				value={filter}
				onChange={(e) => setFilter(e.target.value)}
				disabled={!attempts || attempts.length === 0}
			/>
			{hasAttempts && (
				<ul className="Attempt-List" id="attempts-info-list">
					{filteredAttempts.map(attempt => (
						<LoginAttempt
							key={attempt.id}
							loginId={attempt.loginId}
							date={new Date(attempt.date).toLocaleString()}
						/>
					))}
				</ul>
			)}
		</div>
	);
}

export default LoginAttemptList;