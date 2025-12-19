import React, {useState} from "react";
import './LoginForm.css';
import { Button, TextField, Paper, Typography } from "@mui/material";

const LoginForm = ({ onSubmit }) => {
  const [login, setLogin] = useState("");
  const [password, setPassword] = useState("");

  const handleSubmit = (event) => {
    event.preventDefault();

    onSubmit({ login, password });

    setLogin("");
    setPassword("");
  };

  return (
     <Paper elevation={3} sx={{ p: 3, maxWidth: 400, m: "2em auto" }}>
      <Typography variant="h5" align="center">Login</Typography>

      <form onSubmit={handleSubmit}>
        <TextField
          label="Username"
          fullWidth
          margin="normal"
          value={login}
          onChange={e => setLogin(e.target.value)}
          required
        />

        <TextField
          label="Password"
          type="password"
          fullWidth
          margin="normal"
          value={password}
          onChange={e => setPassword(e.target.value)}
          required
        />

        <Button
          type="submit"
          variant="contained"
          fullWidth
          sx={{ mt: 2 }}
        >
          Continue
        </Button>
      </form>
    </Paper>
  );
};

export default LoginForm;