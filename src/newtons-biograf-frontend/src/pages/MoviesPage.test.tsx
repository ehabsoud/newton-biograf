import { render, screen, within } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import MoviesPage from "./MoviesPage";
import { getMovies } from "../services/movieService";

vi.mock("../services/movieService", () => ({
    getMovies: vi.fn(),
}));

const mockedGetMovies = vi.mocked(getMovies);

describe("MoviesPage", () => {
    beforeEach(() => {
        vi.clearAllMocks();
    });

    it("shows loading state while movies are being fetched", () => {
        mockedGetMovies.mockReturnValue(new Promise(() => {}));

        render(<MoviesPage />);

        expect(screen.getByText("Loading movies...")).toBeInTheDocument();
    });

    it("fetches and displays movies with all required details", async () => {
        mockedGetMovies.mockResolvedValue([
            {
                id: 1,
                title: "Inception",
                description: "A thief enters people's dreams.",
                durationMinutes: 148,
                genre: "Sci-Fi",
                ageRating: 15,
                posterUrl: null,
            },
            {
                id: 2,
                title: "The Lion King",
                description: "A young lion must reclaim his kingdom.",
                durationMinutes: 88,
                genre: "Animation",
                ageRating: 7,
                posterUrl: null,
            },
        ]);

        render(<MoviesPage />);

        const inceptionTitle = await screen.findByText("Inception");
        const inception = inceptionTitle.closest("article");

        expect(inception).not.toBeNull();
        expect(within(inception!).getByText("Sci-Fi")).toBeInTheDocument();
        expect(within(inception!).getByText("148 min")).toBeInTheDocument();
        expect(within(inception!).getByText("15+")).toBeInTheDocument();
        expect(
            within(inception!).getByText("A thief enters people's dreams.")
        ).toBeInTheDocument();

        const lionKingTitle = screen.getByText("The Lion King");
        const lionKing = lionKingTitle.closest("article");

        expect(lionKing).not.toBeNull();
        expect(within(lionKing!).getByText("Animation")).toBeInTheDocument();
        expect(within(lionKing!).getByText("88 min")).toBeInTheDocument();
        expect(within(lionKing!).getByText("7+")).toBeInTheDocument();
        expect(
            within(lionKing!).getByText("A young lion must reclaim his kingdom.")
        ).toBeInTheDocument();

        expect(mockedGetMovies).toHaveBeenCalled();
    });

    it("shows an empty state when no movies are returned", async () => {
        mockedGetMovies.mockResolvedValue([]);

        render(<MoviesPage />);

        expect(
            await screen.findByText("No movies match the selected filters.")
        ).toBeInTheDocument();
    });

    it("shows an error message when loading movies fails", async () => {
        mockedGetMovies.mockRejectedValue(new Error("Failed to load"));

        render(<MoviesPage />);

        expect(
            await screen.findByText("Could not load movies.")
        ).toBeInTheDocument();
    });
});