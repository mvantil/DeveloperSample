import { render, screen, fireEvent } from '@testing-library/react';
import '@testing-library/jest-dom';
import App from './App';

describe('Login Flow - Core Logic', () => {
    global.crypto = {
        randomUUID: () => 'test-uuid'
    };

    test('Login attempts display: empty initially, shows after submit', () => {
        render(<App />);

        // Initially no attempts
        expect(screen.queryByRole('listitem')).not.toBeInTheDocument();

        // Fill form
        fireEvent.change(screen.getByLabelText(/name/i), {
            target: { value: 'john' }
        });

        fireEvent.change(screen.getByLabelText(/password/i), {
            target: { value: '1234' }
        });

        fireEvent.click(screen.getByRole('button', { name: /submit/i }));

        // Attempt appears
        expect(screen.getByText(/john/i)).toBeInTheDocument();
    });

    describe('Submit button disabled logic', () => {

        it.each([
            ['', ''],
            ['john', ''],
            ['', '1234'],
        ])(
            'submit disabled when loginId="%s" password="%s"',
            (loginId, password) => {
                render(<App />);

                fireEvent.change(screen.getByLabelText(/name/i), {
                    target: { value: loginId }
                });

                fireEvent.change(screen.getByLabelText(/password/i), {
                    target: { value: password }
                });

                const button = screen.getByRole('button', { name: /submit/i });
                expect(button).toBeDisabled();
            }
        );

        test('submit enabled when both fields provided', () => {
            render(<App />);

            fireEvent.change(screen.getByLabelText(/name/i), {
                target: { value: 'john' }
            });

            fireEvent.change(screen.getByLabelText(/password/i), {
                target: { value: '1234' }
            });

            const button = screen.getByRole('button', { name: /submit/i });
            expect(button).not.toBeDisabled();
        });

    });

    describe('Filter input behavior', () => {

        test('filter disabled when no attempts exist', () => {
            render(<App />);
            const filterInput = screen.getByPlaceholderText(/filter/i);
            expect(filterInput).toBeDisabled();
        });

        test('filter enabled when attempts exist', () => {
            render(<App />);

            fireEvent.change(screen.getByLabelText(/name/i), {
                target: { value: 'john' }
            });

            fireEvent.change(screen.getByLabelText(/password/i), {
                target: { value: '1234' }
            });

            fireEvent.click(screen.getByRole('button', { name: /submit/i }));

            const filterInput = screen.getByPlaceholderText(/filter/i);
            expect(filterInput).not.toBeDisabled();
        });

    });
});