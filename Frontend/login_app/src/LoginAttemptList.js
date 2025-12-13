
import React, { useState } from "react";
import "./LoginAttemptList.css";

const LoginAttemptList = ({ attempts }) => {
    const [filter, setFilter] = useState("");

    // Filter attempts based on login name
    const filteredAttempts = attempts.filter((attempt) =>
        attempt.login.toLowerCase().includes(filter.toLowerCase())       
    );
    console.log("filter",filteredAttempts);

    return (
        <div className="Attempt-List-Main">
            <p>Recent activity</p>
            <input
                type="text"
                placeholder="Filter by login..."
                value={filter}
                onChange={(e) => setFilter(e.target.value)}
            />
            {filteredAttempts.length === 0 ? (
                <p>No login attempts found.</p>
            ) : (
                <ul className="Attempt-List">
                    {filteredAttempts.map((attempt, index) => (
                        <li key={index}>
                            <strong>Login:</strong> {attempt.login} |{" "}
                            <strong>Password:</strong> {attempt.password} |{" "}
                            <strong>Time:</strong> {attempt.timestamp}
                        </li>
                    ))}
                </ul>
            )}
        </div>
    );
};

export default LoginAttemptList;