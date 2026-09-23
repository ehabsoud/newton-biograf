import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import ShowtimesPage from "./ShowtimesPage";
import { getShowtimes } from "../services/showtimeService";

vi.mock("../services/showtimeService", () => ({
    getShowtimes: vi.fn(),
}));

const mockedGetShowtimes = vi.mocked(getShowtimes);

describe("ShowtimesPage", () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it("shows loading state while showtimes are being fetched", () => {
        mockedGetShowtimes.mockReturnValue(new Promise(() => {
        }));

        render(<ShowtimesPage/>);

        expect(screen.getByText("Loading showtimes...")).toBeInTheDocument();
    });

    it("displays showtimes returned from the service", async () => {
        mockedGetShowtimes.mockResolvedValue([
            {
                id: 1,
                movieId: 1,
                auditoriumId: 1,
                startTime: "2026-09-25T18:30:00",
                basePrice: 120,
                movieTitle: "Inception",
                auditoriumName: "Auditorium 1",
            },
        ]);
        render(<ShowtimesPage/>);

        expect(await screen.findByText("Inception")).toBeInTheDocument();
        expect(screen.getByText("Auditorium 1")).toBeInTheDocument();
        expect(screen.getByText("2026-09-25")).toBeInTheDocument();
        expect(screen.getByText("18:30")).toBeInTheDocument();
    });

    it("shows an empty state when no showtimes are available", async () => {
        mockedGetShowtimes.mockResolvedValue([]);

        render(<ShowtimesPage/>);

        expect(
            await screen.findByText("No showtimes are currently available.")
        ).toBeInTheDocument();
    });

    it("shows an error message when showtimes cannot be loaded", async () => {
        mockedGetShowtimes.mockRejectedValue(new Error("Failed to load"));

        render(<ShowtimesPage/>);

        expect(
            await screen.findByText("Could not load showtimes.")
        ).toBeInTheDocument();
    });
    it("refetches and updates the list when a filter changes", async () => {
        mockedGetShowtimes.mockResolvedValueOnce([
            {
                id: 1,
                movieId: 1,
                auditoriumId: 1,
                startTime: "2026-09-25T18:30:00",
                basePrice: 120,
                movieTitle: "Inception",
                auditoriumName: "Auditorium 1",
            },
        ]);

        render(<ShowtimesPage/>);

        expect(await screen.findByText("Inception")).toBeInTheDocument();

        // Change the auditorium filter; the next call to getShowtimes should
        // return a different showtime, and the view should update to match.
        mockedGetShowtimes.mockResolvedValueOnce([
            {
                id: 2,
                movieId: 2,
                auditoriumId: 2,
                startTime: "2026-09-26T20:00:00",
                basePrice: 100,
                movieTitle: "Bee Movie",
                auditoriumName: "Auditorium 2",
            },
        ]);

        const auditoriumInput = screen.getByLabelText(/auditorium/i);
        fireEvent.change(auditoriumInput, {target: {value: "2"}});

        expect(await screen.findByText("Bee Movie")).toBeInTheDocument();
        expect(screen.queryByText("Inception")).not.toBeInTheDocument();

        expect(mockedGetShowtimes).toHaveBeenLastCalledWith({
            date: undefined,
            auditoriumId: 2,
            genre: undefined,
        });
    });

    it("sends the correct filter values to getShowtimes when date and genre are set", async () => {
        mockedGetShowtimes.mockResolvedValue([]);

        render(<ShowtimesPage/>);

        // Wait for the initial (unfiltered) load to finish first.
        await screen.findByText("No showtimes are currently available.");

        const dateInput = screen.getByLabelText(/date/i);
        fireEvent.change(dateInput, {target: {value: "2026-09-22"}});

        const genreInput = screen.getByLabelText(/genre/i);
        fireEvent.change(genreInput, {target: {value: "Sci-Fi"}});

        // Genre is debounced (300ms). Since every call resolves to the same
        // empty list, we can't rely on the rendered text to know the debounce
        // has settled - wait directly on the mock's last call instead.
        await waitFor(() => {
            expect(mockedGetShowtimes).toHaveBeenLastCalledWith({
                date: "2026-09-22",
                auditoriumId: undefined,
                genre: "Sci-Fi",
            });
        });
    });
});