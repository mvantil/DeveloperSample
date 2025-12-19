import React, { useState } from "react";
import "./LoginAttemptList.css";
import {
  TextField,
  List,
  ListItem,
  ListItemText,
  Paper,
  Typography
} from "@mui/material";

const LoginAttemptList = ({ attempts }) => {
  const [filter, setFilter] = useState("");

  const filteredAttempts = attempts.filter(a =>
    a.login?.toLowerCase().includes(filter?.toLowerCase())
  );

  return (
    <Paper elevation={3} sx={{ p: 2, maxWidth: 400, m: "auto" }}>
      <Typography variant="h6">Recent Activity</Typography>

      <TextField
        placeholder="Filter..."
        fullWidth
        margin="normal"
        value={filter}
        onChange={e => setFilter(e.target.value)}
      />

      <List>
        {filteredAttempts.length === 0 && (
          <ListItem>
            <ListItemText primary="No activity" />
          </ListItem>
        )}

        {filteredAttempts.map((a, i) => (
          <ListItem key={i} divider>
            <ListItemText
              primary={a.login}
              secondary={a.time}
            />
          </ListItem>
        ))}
      </List>
    </Paper>
  );
};

export default LoginAttemptList;