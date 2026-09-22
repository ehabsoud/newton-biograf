import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import StaffShowtimesOverview from "./StaffShowtimesOverview";
import { getShowtimes } from "../services/showtimeService";

vi.mock("../services/showtimeService", () => ({
    getShowtimes: vi.fn(),
}));

const mockedGetShowtimes = vi.mocked(getShowtimes);

describe("StaffShowtimesOverview", () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it("shows loading state while showtimes are being fetched", () => {
        mockedGetShowtimes.mockReturnValue(new Promise(() => { }));

        render(<StaffShowtimesOverview />);

        expect(screen.getByText("Loading showtimes...")).toBeInTheDocument();
    });

    it("displays showtimes returned from the service, sorted by start time", async () => {
        mockedGetShowtimes.mockResolvedValue([
            {
                id: 2,
                movieId: 2,
                auditoriumId: 2,
                startTime: "2026-09-26T20:00:00",
                basePrice: 140,
                movieTitle: "Dune",
                auditoriumName: "Auditorium 2",
            },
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
        render(<StaffShowtimesOverview />);

        expect(await screen.findByText("Inception")).toBeInTheDocument();
        expect(screen.getByText("Auditorium 1")).toBeInTheDocument();
        expect(screen.getByText("2026-09-25")).toBeInTheDocument();
        expect(screen.getByText("18:30")).toBeInTheDocument();

        expect(screen.getByText("Dune")).toBeInTheDocument();
        expect(screen.getByText("Auditorium 2")).toBeInTheDocument();
        expect(screen.getByText("2026-09-26")).toBeInTheDocument();
        expect(screen.getByText("20:00")).toBeInTheDocument();

        const rows = screen.getAllByRole("row");
        // rows[0] is the header row.
        expect(rows[1]).toHaveTextContent("Inception");
        expect(rows[2]).toHaveTextContent("Dune");
    });

    it("shows an empty state when no showtimes are available", async () => {
        mockedGetShowtimes.mockResolvedValue([]);

        render(<StaffShowtimesOverview />);

        expect(
            await screen.findByText("No showtimes are currently available.")
        ).toBeInTheDocument();
    });

    it("shows an error message when showtimes cannot be loaded", async () => {
        mockedGetShowtimes.mockRejectedValue(new Error("Failed to load"));

        render(<StaffShowtimesOverview />);

        expect(
            await screen.findByText("Could not load showtimes.")
        ).toBeInTheDocument();
    });
});
