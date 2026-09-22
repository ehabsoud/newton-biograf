import { render, screen } from "@testing-library/react";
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
        mockedGetShowtimes.mockReturnValue(new Promise(() => { }));

        render(<ShowtimesPage />);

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
        render(<ShowtimesPage />);

        expect(await screen.findByText("Inception")).toBeInTheDocument();
        expect(screen.getByText("Auditorium 1")).toBeInTheDocument();
        expect(screen.getByText("2026-09-25")).toBeInTheDocument();
        expect(screen.getByText("18:30")).toBeInTheDocument();
    });

    it("shows an empty state when no showtimes are available", async () => {
        mockedGetShowtimes.mockResolvedValue([]);

        render(<ShowtimesPage />);

        expect(
            await screen.findByText("No showtimes are currently available.")
        ).toBeInTheDocument();
    });

    it("shows an error message when showtimes cannot be loaded", async () => {
        mockedGetShowtimes.mockRejectedValue(new Error("Failed to load"));

        render(<ShowtimesPage />);

        expect(
            await screen.findByText("Could not load showtimes.")
        ).toBeInTheDocument();
    });
});